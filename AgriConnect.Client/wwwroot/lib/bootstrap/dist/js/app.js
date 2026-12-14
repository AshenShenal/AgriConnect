(() => {
    const https = window.location.protocol === "https:";
    const api = {
        farmer: `${https ? "https" : "http"}://localhost:${https ? "7269" : "5067"}/api`,
        supplier: `${https ? "https" : "http"}://localhost:${https ? "7074" : "5247"}/api`,
        officer: `${https ? "https" : "http"}://localhost:${https ? "7187" : "5198"}/api`,
        admin: `${https ? "https" : "http"}://localhost:${https ? "7052" : "5049"}/api`
    };
    const state = {
        page: "dashboard",
        user: readUser(),
        requests: [],
        crops: [],
        modalSubmit: null,
        toastTimer: null
    };
    const content = document.querySelector("#page-content");
    const backdrop = document.querySelector("#modal-backdrop");

    content.addEventListener("error", event => {
        const image = event.target;
        if (!(image instanceof HTMLImageElement) || !image.classList.contains("crop-photo")) return;
        console.warn(`Crop photo could not be loaded: ${image.src}. Showing the default illustration.`);
        image.closest(".crop-art")?.classList.remove("crop-art--photo");
        image.remove();
    }, true);

    function readUser() {
        try {
            return JSON.parse(localStorage.getItem("agriconnect.user") || "null");
        } catch {
            return null;
        }
    }

    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, character => ({
            "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
        })[character]);
    }

    function formatDate(value) {
        if (!value) return "—";
        const date = new Date(value);
        return Number.isNaN(date.getTime()) ? "—" : new Intl.DateTimeFormat(undefined, { dateStyle: "medium" }).format(date);
    }

    function formatMoney(value) {
        const amount = Number(value);
        return Number.isFinite(amount) ? new Intl.NumberFormat(undefined, { style: "currency", currency: "LKR", maximumFractionDigits: 2 }).format(amount) : "—";
    }

    function statusTag(status) {
        const value = String(status || "Unknown");
        const kind = value.toLowerCase().replace(/[^a-z0-9]+/g, "-");
        return `<span class="status status-${escapeHtml(kind)}">${escapeHtml(value)}</span>`;
    }

    async function request(service, path, options = {}) {
        const headers = new Headers(options.headers || {});
        if (options.body && !headers.has("Content-Type")) headers.set("Content-Type", "application/json");
        if (state.user?.token) headers.set("Authorization", `Bearer ${state.user.token}`);

        let response;
        try {
            response = await fetch(`${api[service]}${path}`, { ...options, headers });
        } catch {
            throw new Error(`Could not connect to the ${service} service. Check that it is running and try again.`);
        }

        const text = await response.text();
        let result = null;
        if (text) {
            try {
                result = JSON.parse(text);
            } catch {
                result = text;
            }
        }
        if (!response.ok) {
            const message = result && typeof result === "object" ? result.message : "";
            throw new Error(message || `The ${service} service returned ${response.status}.`);
        }
        return result;
    }

    function toast(message, kind = "success") {
        const region = document.querySelector("#toast-region");
        region.innerHTML = `<div class="toast toast-${kind}">${escapeHtml(message)}</div>`;
        window.clearTimeout(state.toastTimer);
        state.toastTimer = window.setTimeout(() => { region.innerHTML = ""; }, 4200);
    }

    function updateAccount() {
        const area = document.querySelector("#account-area");
        if (!state.user) {
            area.innerHTML = `<button class="button button-outline button-small" data-action="login">Sign in</button>`;
            return;
        }
        const initials = state.user.fullName.split(/\s+/).slice(0, 2).map(part => part[0] || "").join("").toUpperCase();
        area.innerHTML = `<span class="account-role">${escapeHtml(state.user.role || "Member")}</span>
            <button class="account-button" type="button" data-action="account-menu" aria-label="Account options">
                <span class="avatar">${escapeHtml(initials || "A")}</span><span class="account-name">${escapeHtml(state.user.fullName)}</span><span class="chevron">⌄</span>
            </button>
            <div class="account-menu" id="account-menu" hidden><span>${escapeHtml(state.user.email)}</span><button type="button" data-action="logout">Sign out</button></div>`;
    }

    function pageHeader(title, description, action = "") {
        return `<div class="page-heading"><div><div class="eyebrow">YOUR AGRICULTURE NETWORK</div><h1>${title}</h1><p>${description}</p></div>${action}</div>`;
    }

    function emptyState(icon, title, description) {
        return `<div class="empty-state"><span class="empty-icon">${icon}</span><strong>${title}</strong><p>${description}</p></div>`;
    }

    function tableEmpty(columns, title, description) {
        return `<tr><td colspan="${columns}">${emptyState("◌", title, description)}</td></tr>`;
    }

    function errorState(error) {
        return `<div class="inline-error"><strong>Unable to load this data</strong><span>${escapeHtml(error.message || error)}</span></div>`;
    }

    function requestRows(rows, showQuoteAction = false, showReviewAction = false) {
        if (!rows.length) return tableEmpty(6, "No supply requests yet", "New requests will appear here when farmers need supplies.");
        return rows.map(item => `<tr>
            <td><span class="table-id">#${escapeHtml(item.supplyRequestId)}</span></td>
            <td><strong>${escapeHtml(item.itemName)}</strong><small>${escapeHtml(item.quantity)} units</small></td>
            <td>${escapeHtml(item.farmer?.fullName || `Farmer ${item.farmerId}`)}</td>
            <td>${escapeHtml(item.deliveryLocation)}</td>
            <td>${statusTag(item.status)}</td>
            <td>${showQuoteAction
                ? `<button class="table-action" data-action="quotes" data-id="${escapeHtml(item.supplyRequestId)}">View quotes <span>→</span></button>`
                : showReviewAction
                    ? `<div class="row-actions"><button class="button button-soft button-small" data-action="review" data-status="Verified" data-id="${escapeHtml(item.supplyRequestId)}">Verify</button><button class="button button-danger button-small" data-action="review" data-status="Rejected" data-id="${escapeHtml(item.supplyRequestId)}">Reject</button></div>`
                    : formatDate(item.preferredDate)}</td>
        </tr>`).join("");
    }

    function normalizeCropName(value) {
        return String(value ?? "").normalize("NFKC").toLowerCase().replace(/\s+/g, "");
    }

    function cropVariety(crop) {
        return normalizeCropName(
            crop.riceVariety ?? crop.riceType ?? crop.variety ?? crop.varietyName ?? crop.cropVariety
        );
    }

    function cropPhoto(crop) {
        const name = normalizeCropName(crop.cropName);
        const variety = cropVariety(crop);

        if (name === "redrice" || (name === "rice" && variety.includes("red"))) return "red-rice.webp";
        if (name === "whiterice" || (name === "rice" && variety.includes("white"))) return "white-rice.webp";
        if (name === "rice") return "white-rice.webp";
        if (name === "corn" || name === "maize") return "corn.webp";
        if (name === "kurakkan" || name === "fingermillet" || name === "ragi") return "kurakkan.webp";
        return null;
    }

    function cropCards(rows) {
        if (!rows.length) return emptyState("◈", "No crop listings yet", "Farmer listings will show up here when they are ready for market.");
        const genericRiceListings = rows.filter(crop =>
            normalizeCropName(crop.cropName) === "rice" && !cropVariety(crop)
        );
        const redRiceListing = genericRiceListings.length > 1 ? genericRiceListings[0] : null;

        return `<div class="crop-grid">${rows.map((crop, index) => {
            const displayName = crop === redRiceListing ? "Red Rice" : crop.cropName;
            const photo = crop === redRiceListing ? "red-rice.webp" : cropPhoto(crop);
            return `<article class="crop-card">
            <div class="crop-art crop-art-${index % 4}${photo ? " crop-art--photo" : ""}">${photo ? `<img class="crop-photo" src="/images/crops/${photo}" alt="${escapeHtml(displayName || "Crop")} growing in a field" loading="lazy" decoding="async">` : ""}<span>${escapeHtml((displayName || "C").slice(0, 1).toUpperCase())}</span><i>✳</i><span class="crop-image-label">FIELD FRESH</span></div>
            <div class="crop-card-body"><div class="crop-card-top">${statusTag(crop.status)}<span class="crop-id">#${escapeHtml(crop.cropListingId)}</span></div>
                <h3>${escapeHtml(displayName)}</h3><p class="crop-location">⌖ ${escapeHtml(crop.location)}</p>
                <div class="crop-card-bottom"><span><strong>${escapeHtml(crop.quantity)}</strong> kg available</span><strong class="crop-price">${formatMoney(crop.pricePerKg)}<small> / kg</small></strong></div>
            </div>
        </article>`;
        }).join("")}</div>`;
    }

    async function loadDashboard() {
        content.innerHTML = `<div class="loading-state"><span class="spinner"></span>Gathering your field updates…</div>`;
        const [requestsResult, cropsResult, statsResult] = await Promise.allSettled([
            request("farmer", "/SupplyRequest"),
            request("farmer", "/CropListing"),
            request("admin", "/admin/statistics")
        ]);
        if (requestsResult.status === "fulfilled") state.requests = requestsResult.value || [];
        if (cropsResult.status === "fulfilled") state.crops = cropsResult.value || [];

        const requestsError = requestsResult.status === "rejected" ? requestsResult.reason : null;
        const cropsError = cropsResult.status === "rejected" ? cropsResult.reason : null;
        const stats = statsResult.status === "fulfilled" ? statsResult.value : null;
        const greeting = state.user ? `Good to see you, ${escapeHtml(state.user.fullName.split(" ")[0])}.` : "A better harvest starts with a stronger connection.";
        const activity = state.requests.slice(0, 4);

        content.innerHTML = `${pageHeader("A thriving network, at a glance", greeting,
            `<button class="button button-primary" data-action="new-request"><span>＋</span> Create request</button>`)}
            <section class="welcome-banner"><div class="welcome-copy"><span class="banner-kicker">GROWING TOGETHER</span><h2>Every harvest has a story.<br><em>Let’s grow the next one.</em></h2><p>Bring farmers, suppliers and local experts together in one place.</p><button class="button button-light" data-page="crops">Explore the marketplace <span>→</span></button></div><div class="banner-illustration" aria-hidden="true"><div class="sun"></div><div class="hill hill-back"></div><div class="hill hill-front"></div><span class="field-stem stem-one">✳</span><span class="field-stem stem-two">✳</span><span class="field-stem stem-three">✳</span></div></section>
            <div class="stats-grid">
                ${statCard("Supply requests", stats?.requests ?? state.requests.length, "↗", requestsError)}
                ${statCard("Crop listings", state.crops.length, "◈", cropsError)}
                ${statCard("Community members", stats?.users ?? "—", "♧", statsResult.status === "rejected" ? statsResult.reason : null)}
                ${statCard("Orders in motion", stats?.orders ?? "—", "▤", statsResult.status === "rejected" ? statsResult.reason : null)}
            </div>
            <div class="dashboard-grid">
                <section class="panel activity-panel"><div class="panel-heading"><div><span class="eyebrow">LATEST ACTIVITY</span><h2>Supply requests</h2></div><button class="text-link" data-page="requests">All requests <span>→</span></button></div>
                    ${requestsError ? errorState(requestsError) : `<div class="table-wrap"><table><thead><tr><th>Request</th><th>Farmer</th><th>Delivery location</th><th>Status</th></tr></thead><tbody>${activity.length ? activity.map(item => `<tr><td><strong>${escapeHtml(item.itemName)}</strong><small>#${escapeHtml(item.supplyRequestId)} · ${escapeHtml(item.quantity)} units</small></td><td>${escapeHtml(item.farmer?.fullName || `Farmer ${item.farmerId}`)}</td><td>${escapeHtml(item.deliveryLocation)}</td><td>${statusTag(item.status)}</td></tr>`).join("") : tableEmpty(4, "No activity to show", "Create a supply request to get things moving.")}</tbody></table></div>`}
                </section>
                <section class="panel community-panel"><div class="panel-heading"><div><span class="eyebrow">MARKETPLACE</span><h2>Fresh from the field</h2></div><button class="text-link" data-page="crops">Browse crops <span>→</span></button></div>
                    ${cropsError ? errorState(cropsError) : state.crops.slice(0, 3).map(crop => `<div class="mini-crop"><span class="mini-crop-mark">✳</span><span><strong>${escapeHtml(crop.cropName)}</strong><small>${escapeHtml(crop.location)} · ${escapeHtml(crop.quantity)} kg</small></span><b>${formatMoney(crop.pricePerKg)}<small> / kg</small></b></div>`).join("") || emptyState("✳", "Fresh starts here", "There are no crop listings yet.")}
                </section>
            </div>
            ${requestsError && cropsError ? `<div class="service-note">Start the FarmerService on port 5067 to load live requests and listings.</div>` : ""}`;
    }

    function statCard(label, value, icon, error) {
        return `<article class="stat-card"><div class="stat-top"><span>${label}</span><span class="stat-icon">${icon}</span></div><strong class="stat-value">${error ? "—" : escapeHtml(value)}</strong><small>${error ? "Service unavailable" : "Across your network"}</small></article>`;
    }

    async function loadRequests() {
        content.innerHTML = `<div class="loading-state"><span class="spinner"></span>Loading supply requests…</div>`;
        try {
            state.requests = await request("farmer", "/SupplyRequest") || [];
            let orders = [];
            let orderError = null;
            if (state.user?.role?.toLowerCase() === "farmer" && state.user.profileId) {
                try { orders = await request("farmer", `/SupplyRequest/orders/${encodeURIComponent(state.user.profileId)}`) || []; }
                catch (error) { orderError = error; }
            }
            content.innerHTML = `${pageHeader("Supply requests", "Find what your farm needs and keep every request moving.",
                `<button class="button button-primary" data-action="new-request"><span>＋</span> New request</button>`)}
                <section class="panel"><div class="panel-heading"><div><span class="eyebrow">SUPPLY NETWORK</span><h2>All requests <span class="count-pill">${state.requests.length}</span></h2></div><span class="panel-note">Latest requests from the community</span></div>
                    <div class="table-wrap"><table><thead><tr><th>Reference</th><th>Item & quantity</th><th>Farmer</th><th>Delivery location</th><th>Status</th><th>Quotations</th></tr></thead><tbody>${requestRows(state.requests, true)}</tbody></table></div></section>
                ${state.user?.role?.toLowerCase() === "farmer" ? `<section class="panel orders-panel"><div class="panel-heading"><div><span class="eyebrow">YOUR FARM</span><h2>Your orders</h2></div></div>${orderError ? errorState(orderError) : orders.length ? `<div class="table-wrap"><table><thead><tr><th>Order</th><th>Quotation</th><th>Total</th><th>Status</th><th>Delivery</th></tr></thead><tbody>${orders.map(order => `<tr><td>#${escapeHtml(order.orderId)}</td><td>#${escapeHtml(order.quotationId)}</td><td>${formatMoney(order.totalAmount)}</td><td>${statusTag(order.status)}</td><td>${escapeHtml(order.delivery?.status || "Not scheduled")}</td></tr>`).join("")}</tbody></table></div>` : emptyState("▤", "No orders yet", "Accepted quotations will appear here.")}</section>` : ""}`;
        } catch (error) {
            content.innerHTML = `${pageHeader("Supply requests", "Find what your farm needs and keep every request moving.", `<button class="button button-primary" data-action="new-request">＋ New request</button>`)}${errorState(error)}`;
        }
    }

    async function loadCrops() {
        content.innerHTML = `<div class="loading-state"><span class="spinner"></span>Opening the marketplace…</div>`;
        try {
            state.crops = await request("farmer", "/CropListing") || [];
            content.innerHTML = `${pageHeader("Crop marketplace", "See what’s growing nearby and bring fresh produce to market.",
                `<button class="button button-primary" data-action="new-crop"><span>＋</span> List a harvest</button>`)}
                <div class="market-toolbar"><div><span class="market-dot"></span> ${state.crops.length} ${state.crops.length === 1 ? "listing" : "listings"} available</div><span>Shared by farmers in your network</span></div>
                ${state.crops.length ? cropCards(state.crops) : `<section class="panel">${emptyState("◈", "The marketplace is ready for its first harvest", "Create a crop listing to connect your produce with local buyers.")}</section>`}`;
        } catch (error) {
            content.innerHTML = `${pageHeader("Crop marketplace", "See what’s growing nearby and bring fresh produce to market.", `<button class="button button-primary" data-action="new-crop">＋ List a harvest</button>`)}${errorState(error)}`;
        }
    }

    async function loadSupplier() {
        content.innerHTML = `<div class="loading-state"><span class="spinner"></span>Preparing the supplier workspace…</div>`;
        const isSupplier = state.user?.role?.toLowerCase() === "supplier";
        const supplierId = state.user?.profileId;
        const results = await Promise.allSettled([
            request("supplier", "/supplier/requests"),
            isSupplier && supplierId ? request("supplier", `/supplier/inventory/${encodeURIComponent(supplierId)}`) : Promise.resolve([]),
            isSupplier && supplierId ? request("supplier", `/supplier/orders/${encodeURIComponent(supplierId)}`) : Promise.resolve([])
        ]);
        const requestsData = results[0].status === "fulfilled" ? results[0].value || [] : null;
        const inventoryData = results[1].status === "fulfilled" ? results[1].value || [] : null;
        const ordersData = results[2].status === "fulfilled" ? results[2].value || [] : null;
        content.innerHTML = `${pageHeader("Supplier workspace", "Turn local demand into reliable supply and fulfilment.",
            `<button class="button button-primary" data-action="new-inventory" ${isSupplier ? "" : "disabled title=\"Sign in as a supplier to add inventory\""}><span>＋</span> Add inventory</button>`)}
            ${!isSupplier ? `<div class="callout"><strong>Supplier sign-in required</strong><span>Sign in with a supplier account to manage inventory, submit quotations and update deliveries.</span><button class="text-link" data-action="login">Sign in <span>→</span></button></div>` : ""}
            <div class="stats-grid supplier-stats"><article class="stat-card"><div class="stat-top"><span>Open opportunities</span><span class="stat-icon">↗</span></div><strong class="stat-value">${requestsData?.length ?? "—"}</strong><small>Requests ready for a quote</small></article><article class="stat-card"><div class="stat-top"><span>Your inventory items</span><span class="stat-icon">▤</span></div><strong class="stat-value">${inventoryData?.length ?? "—"}</strong><small>Items in your catalogue</small></article><article class="stat-card"><div class="stat-top"><span>Orders to fulfil</span><span class="stat-icon">⌁</span></div><strong class="stat-value">${ordersData?.length ?? "—"}</strong><small>Orders linked to your account</small></article><article class="stat-card"><div class="stat-top"><span>Supplier account</span><span class="stat-icon">♧</span></div><strong class="stat-value stat-role">${isSupplier ? "Connected" : "Guest view"}</strong><small>${isSupplier ? `Supplier #${escapeHtml(supplierId)}` : "Sign in to get started"}</small></article></div>
            <section class="panel"><div class="panel-heading"><div><span class="eyebrow">COMMUNITY DEMAND</span><h2>Requests to quote <span class="count-pill">${requestsData?.length ?? "—"}</span></h2></div></div>${requestsData ? `<div class="table-wrap"><table><thead><tr><th>Request</th><th>Farmer</th><th>Location</th><th>Status</th><th>Preferred date</th><th></th></tr></thead><tbody>${requestsData.length ? requestsData.map(item => `<tr><td><strong>${escapeHtml(item.itemName)}</strong><small>#${escapeHtml(item.supplyRequestId)} · ${escapeHtml(item.quantity)} units</small></td><td>${escapeHtml(item.farmer?.fullName || `Farmer ${item.farmerId}`)}</td><td>${escapeHtml(item.deliveryLocation)}</td><td>${statusTag(item.status)}</td><td>${formatDate(item.preferredDate)}</td><td><button class="table-action" data-action="quote" data-id="${escapeHtml(item.supplyRequestId)}" ${isSupplier ? "" : "disabled"}>Send quote →</button></td></tr>`).join("") : tableEmpty(6, "No open requests", "New supplier opportunities will show up here.")}</tbody></table></div>` : errorState(results[0].reason)}</section>
            <section class="panel"><div class="panel-heading"><div><span class="eyebrow">YOUR CATALOGUE</span><h2>Inventory</h2></div></div>${inventoryData ? inventoryData.length ? `<div class="table-wrap"><table><thead><tr><th>Item</th><th>In stock</th><th>Unit price</th><th>Status</th></tr></thead><tbody>${inventoryData.map(item => `<tr><td><strong>${escapeHtml(item.itemName)}</strong><small>Inventory #${escapeHtml(item.inventoryId)}</small></td><td>${escapeHtml(item.quantityInStock)} ${escapeHtml(item.unit)}</td><td>${formatMoney(item.unitPrice)}</td><td>${statusTag(item.status)}</td></tr>`).join("")}</tbody></table></div>` : emptyState("▤", "Your catalogue is waiting", "Add inventory to make your products visible to the network.") : isSupplier ? errorState(results[1].reason) : `<p class="panel-note panel-empty">Sign in as a supplier to view your inventory.</p>`}</section>
            <section class="panel"><div class="panel-heading"><div><span class="eyebrow">FULFILMENT</span><h2>Supplier orders</h2></div></div>${ordersData ? ordersData.length ? `<div class="table-wrap"><table><thead><tr><th>Order</th><th>Quotation</th><th>Total</th><th>Delivery status</th><th></th></tr></thead><tbody>${ordersData.map(order => `<tr><td>#${escapeHtml(order.orderId)}</td><td>#${escapeHtml(order.quotationId)}</td><td>${formatMoney(order.totalAmount)}</td><td>${statusTag(order.delivery?.status || order.status)}</td><td><button class="table-action" data-action="delivery" data-id="${escapeHtml(order.orderId)}">Update delivery →</button></td></tr>`).join("")}</tbody></table></div>` : emptyState("⌁", "No orders to fulfil", "Orders accepted by farmers will appear here.") : isSupplier ? errorState(results[2].reason) : `<p class="panel-note panel-empty">Sign in as a supplier to view orders.</p>`}</section>`;
    }

    async function loadOfficer() {
        content.innerHTML = `<div class="loading-state"><span class="spinner"></span>Loading requests for review…</div>`;
        try {
            const rows = await request("officer", "/officer/requests/pending") || [];
            content.innerHTML = `${pageHeader("Request review", "Review supply needs and help keep the network trustworthy.",
                `<span class="review-count"><strong>${rows.length}</strong> awaiting review</span>`)}
                ${state.user?.role?.toLowerCase() !== "agricultureofficer" ? `<div class="callout"><strong>Officer sign-in required for decisions</strong><span>Pending requests are visible to the network. Sign in as an agriculture officer to verify or reject them.</span><button class="text-link" data-action="login">Sign in <span>→</span></button></div>` : ""}
                <section class="panel"><div class="panel-heading"><div><span class="eyebrow">PENDING QUEUE</span><h2>Needs your attention</h2></div><span class="panel-note">A quick review keeps the marketplace dependable.</span></div>
                    <div class="table-wrap"><table><thead><tr><th>Reference</th><th>Item & quantity</th><th>Farmer</th><th>Delivery location</th><th>Status</th><th>Decision</th></tr></thead><tbody>${rows.length ? rows.map(item => `<tr><td><span class="table-id">#${escapeHtml(item.supplyRequestId)}</span></td><td><strong>${escapeHtml(item.itemName)}</strong><small>${escapeHtml(item.quantity)} units · ${formatDate(item.preferredDate)}</small></td><td>${escapeHtml(item.farmer?.fullName || `Farmer ${item.farmerId}`)}</td><td>${escapeHtml(item.deliveryLocation)}</td><td>${statusTag(item.status)}</td><td><div class="row-actions"><button class="button button-soft button-small" data-action="review" data-status="Verified" data-id="${escapeHtml(item.supplyRequestId)}" ${state.user?.role?.toLowerCase() === "agricultureofficer" ? "" : "disabled"}>Verify</button><button class="button button-danger button-small" data-action="review" data-status="Rejected" data-id="${escapeHtml(item.supplyRequestId)}" ${state.user?.role?.toLowerCase() === "agricultureofficer" ? "" : "disabled"}>Reject</button></div></td></tr>`).join("") : tableEmpty(6, "All caught up", "There are no pending requests to review.")}</tbody></table></div></section>`;
        } catch (error) {
            content.innerHTML = `${pageHeader("Request review", "Review supply needs and help keep the network trustworthy.")}${errorState(error)}`;
        }
    }

    async function loadAdmin() {
        content.innerHTML = `<div class="loading-state"><span class="spinner"></span>Loading network administration…</div>`;
        const [usersResult, statsResult] = await Promise.allSettled([
            request("admin", "/admin/users"),
            request("admin", "/admin/statistics")
        ]);
        const users = usersResult.status === "fulfilled" ? usersResult.value || [] : null;
        const stats = statsResult.status === "fulfilled" ? statsResult.value : null;
        content.innerHTML = `${pageHeader("Network administration", "Manage access and keep track of the growing community.",
            `<button class="button button-primary" data-action="new-user"><span>＋</span> Add member</button>`)}
            <div class="stats-grid"><article class="stat-card"><div class="stat-top"><span>Total members</span><span class="stat-icon">♧</span></div><strong class="stat-value">${stats?.users ?? "—"}</strong><small>Registered network accounts</small></article><article class="stat-card"><div class="stat-top"><span>Farmers</span><span class="stat-icon">✳</span></div><strong class="stat-value">${stats?.farmers ?? "—"}</strong><small>Growing the harvest</small></article><article class="stat-card"><div class="stat-top"><span>Suppliers</span><span class="stat-icon">▤</span></div><strong class="stat-value">${stats?.suppliers ?? "—"}</strong><small>Supporting the supply chain</small></article><article class="stat-card"><div class="stat-top"><span>Quotations</span><span class="stat-icon">↗</span></div><strong class="stat-value">${stats?.quotations ?? "—"}</strong><small>Offers shared with farmers</small></article></div>
            <section class="panel"><div class="panel-heading"><div><span class="eyebrow">MEMBER DIRECTORY</span><h2>Network members <span class="count-pill">${users?.length ?? "—"}</span></h2></div><span class="panel-note">Personal account details stay private.</span></div>
                ${users ? `<div class="table-wrap"><table><thead><tr><th>Member</th><th>Role</th><th>Joined</th><th>Account</th><th></th></tr></thead><tbody>${users.length ? users.map(user => `<tr><td><strong>${escapeHtml(user.fullName)}</strong><small>${escapeHtml(user.email)}</small></td><td><span class="role-pill">${escapeHtml(user.role)}</span></td><td>${formatDate(user.createdAt)}</td><td>${user.isActive ? statusTag("Active") : statusTag("Inactive")}</td><td><button class="table-action" data-action="toggle-user" data-id="${escapeHtml(user.userId)}" data-active="${!user.isActive}">${user.isActive ? "Deactivate" : "Activate"} →</button></td></tr>`).join("") : tableEmpty(5, "No members yet", "New member accounts will appear in this directory.")}</tbody></table></div>` : errorState(usersResult.reason)}</section>`;
    }

    async function renderPage() {
        const names = { dashboard: "Overview", requests: "Supply requests", crops: "Crop marketplace", supplier: "Supplier workspace", officer: "Request review", admin: "Administration" };
        document.querySelector("#current-section").textContent = names[state.page] || "Overview";
        document.querySelectorAll(".nav-link").forEach(button => button.classList.toggle("active", button.dataset.page === state.page));
        updateAccount();
        document.querySelector("#sidebar").classList.remove("sidebar-open");

        if (state.page === "dashboard") return loadDashboard();
        if (state.page === "requests") return loadRequests();
        if (state.page === "crops") return loadCrops();
        if (state.page === "supplier") return loadSupplier();
        if (state.page === "officer") return loadOfficer();
        if (state.page === "admin") return loadAdmin();
    }

    function navigate(page) {
        if (!page) return;
        state.page = page;
        renderPage();
    }

    function showModal(title, markup, submit = null) {
        document.querySelector("#modal-title").textContent = title;
        document.querySelector("#modal-content").innerHTML = markup;
        state.modalSubmit = submit;
        backdrop.hidden = false;
        document.body.classList.add("modal-open");
        window.setTimeout(() => backdrop.querySelector("input, select, textarea, button")?.focus(), 0);
    }

    function closeModal() {
        backdrop.hidden = true;
        document.body.classList.remove("modal-open");
        state.modalSubmit = null;
    }

    function field(label, name, type = "text", required = true, attributes = "") {
        return `<label class="form-field"><span>${label}</span><input name="${name}" type="${type}" ${required ? "required" : ""} ${attributes}></label>`;
    }

    function openRequestForm() {
        if (!state.user || state.user.role?.toLowerCase() !== "farmer") {
            toast("Sign in with a farmer account to create a supply request.", "error");
            openAuthForm("login");
            return;
        }
        const minDate = new Date().toISOString().slice(0, 10);
        showModal("Create a supply request", `<p class="modal-intro">Tell the network what your farm needs and when you need it.</p><form id="modal-form" class="form-grid">
            ${field("Item needed", "itemName", "text", true, 'placeholder="e.g. Organic fertilizer"')}
            ${field("Quantity", "quantity", "number", true, 'min="1" step="1" placeholder="How many units?"')}
            ${field("Delivery location", "deliveryLocation", "text", true, 'placeholder="Town, region"')}
            ${field("Preferred delivery date", "preferredDate", "date", true, `min="${minDate}"`)}
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button button-primary" type="submit">Submit request <span>→</span></button></div>
        </form>`, async data => {
            await request("farmer", "/SupplyRequest", { method: "POST", body: JSON.stringify({
                farmerId: Number(state.user.profileId), itemName: data.itemName.trim(), quantity: Number(data.quantity),
                deliveryLocation: data.deliveryLocation.trim(), preferredDate: new Date(`${data.preferredDate}T12:00:00`).toISOString()
            }) });
            toast("Your supply request was submitted.");
            await renderPage();
        });
    }

    function openCropForm() {
        if (!state.user || state.user.role?.toLowerCase() !== "farmer") {
            toast("Sign in with a farmer account to list a crop.", "error");
            openAuthForm("login");
            return;
        }
        const maxDate = new Date().toISOString().slice(0, 10);
        showModal("List a crop", `<p class="modal-intro">Share your harvest with buyers and partners in the network.</p><form id="modal-form" class="form-grid">
            ${field("Crop name", "cropName", "text", true, 'placeholder="e.g. Sweet corn"')}
            ${field("Quantity (kg)", "quantity", "number", true, 'min="0.01" step="0.01" placeholder="Available quantity"')}
            ${field("Price per kg", "pricePerKg", "number", true, 'min="0.01" step="0.01" placeholder="0.00"')}
            ${field("Growing location", "location", "text", true, 'placeholder="Town, region"')}
            ${field("Harvest date", "harvestDate", "date", true, `max="${maxDate}"`)}
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button button-primary" type="submit">Publish listing <span>→</span></button></div>
        </form>`, async data => {
            await request("farmer", "/CropListing", { method: "POST", body: JSON.stringify({
                farmerId: Number(state.user.profileId), cropName: data.cropName.trim(), quantity: Number(data.quantity),
                pricePerKg: Number(data.pricePerKg), location: data.location.trim(),
                harvestDate: new Date(`${data.harvestDate}T12:00:00`).toISOString()
            }) });
            toast("Your crop listing is now published.");
            await renderPage();
        });
    }

    function openInventoryForm() {
        if (!state.user || state.user.role?.toLowerCase() !== "supplier") {
            toast("Sign in with a supplier account to manage inventory.", "error");
            openAuthForm("login");
            return;
        }
        showModal("Add inventory", `<p class="modal-intro">Add an item to your supplier catalogue.</p><form id="modal-form" class="form-grid">
            ${field("Item name", "itemName", "text", true, 'placeholder="e.g. Drip irrigation kit"')}
            ${field("Quantity in stock", "quantityInStock", "number", true, 'min="1" step="1"')}
            ${field("Unit", "unit", "text", true, 'placeholder="bag, kg, unit…"')}
            ${field("Unit price", "unitPrice", "number", true, 'min="0.01" step="0.01" placeholder="0.00"')}
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button button-primary" type="submit">Add to catalogue <span>→</span></button></div>
        </form>`, async data => {
            await request("supplier", "/supplier/inventory", { method: "POST", body: JSON.stringify({
                supplierId: Number(state.user.profileId), itemName: data.itemName.trim(), quantityInStock: Number(data.quantityInStock),
                unit: data.unit.trim(), unitPrice: Number(data.unitPrice)
            }) });
            toast("Inventory item added.");
            await renderPage();
        });
    }

    function openQuoteForm(requestId) {
        if (!state.user || state.user.role?.toLowerCase() !== "supplier") {
            toast("Sign in with a supplier account to submit a quote.", "error");
            openAuthForm("login");
            return;
        }
        showModal("Send a quotation", `<p class="modal-intro">Submit your offer for request <strong>#${escapeHtml(requestId)}</strong>.</p><form id="modal-form" class="form-grid">
            ${field("Unit price", "unitPrice", "number", true, 'min="0.01" step="0.01" placeholder="0.00"')}
            ${field("Quantity offered", "quantity", "number", true, 'min="1" step="1"')}
            <label class="form-field form-field-wide"><span>Note for the farmer <small>Optional</small></span><textarea name="notes" rows="3" placeholder="Add delivery or product details"></textarea></label>
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button button-primary" type="submit">Submit quotation <span>→</span></button></div>
        </form>`, async data => {
            await request("supplier", "/supplier/quotations", { method: "POST", body: JSON.stringify({
                supplyRequestId: Number(requestId), supplierId: Number(state.user.profileId), unitPrice: Number(data.unitPrice),
                quantity: Number(data.quantity), notes: data.notes.trim()
            }) });
            toast("Your quotation has been sent.");
            await renderPage();
        });
    }

    async function openQuotations(requestId) {
        showModal(`Quotations for request #${requestId}`, `<div class="loading-state"><span class="spinner"></span>Loading quotations…</div>`);
        try {
            const quotations = await request("farmer", `/SupplyRequest/${encodeURIComponent(requestId)}/quotations`) || [];
            const rows = quotations.map(quote => `<div class="quote-row"><div><strong>${escapeHtml(quote.supplier?.companyName || `Supplier ${quote.supplierId}`)}</strong><small>${escapeHtml(quote.quantity)} units · ${escapeHtml(quote.notes || "No additional notes")}</small></div><div class="quote-price">${formatMoney(quote.totalAmount)}<small>${formatMoney(quote.unitPrice)} / unit</small></div>${state.user?.role?.toLowerCase() === "farmer" && quote.status !== "Selected" ? `<button class="button button-soft button-small" data-action="select-quote" data-id="${escapeHtml(quote.quotationId)}">Choose</button>` : statusTag(quote.status)}</div>`).join("");
            document.querySelector("#modal-content").innerHTML = quotations.length ? `<div class="quote-list">${rows}</div>` : emptyState("↗", "No quotations yet", "Supplier offers will appear here once they respond to this request.");
        } catch (error) {
            document.querySelector("#modal-content").innerHTML = errorState(error);
        }
    }

    function openReviewForm(requestId, status) {
        if (!state.user || state.user.role?.toLowerCase() !== "agricultureofficer") {
            toast("Sign in with an agriculture officer account to review requests.", "error");
            openAuthForm("login");
            return;
        }
        showModal(`${status} request #${requestId}`, `<p class="modal-intro">Add a note for the request record, then confirm your decision.</p><form id="modal-form" class="form-grid">
            <label class="form-field form-field-wide"><span>Review remarks <small>Optional</small></span><textarea name="remarks" rows="4" placeholder="Add a short reason or note"></textarea></label>
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button ${status === "Verified" ? "button-primary" : "button-danger"}" type="submit">${status} request</button></div>
        </form>`, async data => {
            await request("officer", "/officer/requests/verify", { method: "POST", body: JSON.stringify({
                supplyRequestId: Number(requestId), officerId: Number(state.user.profileId), status, remarks: data.remarks.trim()
            }) });
            toast(`Request #${requestId} ${status.toLowerCase()}.`);
            await renderPage();
        });
    }

    function openDeliveryForm(orderId) {
        if (!state.user || state.user.role?.toLowerCase() !== "supplier") {
            toast("Sign in with a supplier account to update deliveries.", "error");
            openAuthForm("login");
            return;
        }
        showModal(`Update order #${orderId}`, `<p class="modal-intro">Keep the farmer up to date on this delivery.</p><form id="modal-form" class="form-grid">
            <label class="form-field"><span>Delivery status</span><select name="status" required><option value="Preparing">Preparing</option><option value="In transit">In transit</option><option value="Delivered">Delivered</option></select></label>
            ${field("Tracking number", "trackingNumber", "text", false, 'placeholder="Optional tracking reference"')}
            ${field("Estimated delivery date", "estimatedDeliveryDate", "date", false)}
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button button-primary" type="submit">Save delivery update <span>→</span></button></div>
        </form>`, async data => {
            await request("supplier", `/supplier/orders/${encodeURIComponent(orderId)}/delivery`, { method: "PUT", body: JSON.stringify({
                status: data.status, trackingNumber: data.trackingNumber.trim(),
                estimatedDeliveryDate: data.estimatedDeliveryDate ? new Date(`${data.estimatedDeliveryDate}T12:00:00`).toISOString() : null
            }) });
            toast("Delivery details updated.");
            await renderPage();
        });
    }

    function openUserForm() {
        showModal("Add a network member", `<p class="modal-intro">Create an account for a farmer, supplier, agriculture officer or administrator.</p><form id="modal-form" class="form-grid">
            ${field("Full name", "fullName", "text", true, 'autocomplete="name"')}
            ${field("Email address", "email", "email", true, 'autocomplete="email"')}
            ${field("Temporary password", "password", "password", true, 'minlength="8" autocomplete="new-password"')}
            ${field("Phone number", "phone", "tel", true, 'autocomplete="tel"')}
            <label class="form-field"><span>Role</span><select name="role" required><option>Farmer</option><option>Supplier</option><option>AgricultureOfficer</option><option>Admin</option></select></label>
            <label class="form-field form-field-wide"><span>Address</span><input name="address" required autocomplete="street-address"></label>
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button button-primary" type="submit">Create account <span>→</span></button></div>
        </form>`, async data => {
            await request("admin", "/admin/users", { method: "POST", body: JSON.stringify({
                fullName: data.fullName.trim(), email: data.email.trim(), password: data.password,
                phone: data.phone.trim(), address: data.address.trim(), role: data.role
            }) });
            toast("Network member added.");
            await renderPage();
        });
    }

    function openAuthForm(mode = "login") {
        const registering = mode === "register";
        showModal(registering ? "Join AgriConnect" : "Welcome back", `<p class="modal-intro">${registering ? "Create your farmer account and join the growing network." : "Sign in to manage your work across the agriculture network."}</p><form id="modal-form" class="form-grid">
            ${registering ? field("Full name", "fullName", "text", true, 'autocomplete="name"') : ""}
            ${field("Email address", "email", "email", true, 'autocomplete="email"')}
            ${field("Password", "password", "password", true, registering ? 'minlength="8" autocomplete="new-password"' : 'autocomplete="current-password"')}
            ${registering ? `${field("Phone number", "phone", "tel", true, 'autocomplete="tel"')}<label class="form-field form-field-wide"><span>Address</span><input name="address" required autocomplete="street-address"></label>` : ""}
            <p class="form-hint form-field-wide">${registering ? "Account registration is currently available for farmers." : "Use the account created for your role. Your role and profile are loaded when you sign in."}</p>
            <div class="form-actions"><button type="button" class="button button-outline" data-action="close-modal">Cancel</button><button class="button button-primary" type="submit">${registering ? "Create farmer account" : "Sign in"} <span>→</span></button></div>
            <button class="auth-switch form-field-wide" type="button" data-action="switch-auth" data-mode="${registering ? "login" : "register"}">${registering ? "Already registered? Sign in" : "New farmer? Create an account"}</button>
        </form>`, async data => {
            if (registering) {
                await request("farmer", "/Auth/register", { method: "POST", body: JSON.stringify({
                    fullName: data.fullName.trim(), email: data.email.trim(), password: data.password,
                    phone: data.phone.trim(), address: data.address.trim()
                }) });
                closeModal();
                toast("Account created. Sign in to continue.");
                window.setTimeout(() => openAuthForm("login"), 0);
                return;
            }
            const result = await request("farmer", "/Auth/login", { method: "POST", body: JSON.stringify({ email: data.email.trim(), password: data.password }) });
            state.user = result;
            localStorage.setItem("agriconnect.user", JSON.stringify(result));
            closeModal();
            toast(`Welcome, ${result.fullName}.`);
            await renderPage();
        });
    }

    document.addEventListener("click", async event => {
        const pageButton = event.target.closest("[data-page]");
        if (pageButton) {
            event.preventDefault();
            navigate(pageButton.dataset.page);
            return;
        }

        const actionButton = event.target.closest("[data-action]");
        if (!actionButton) return;
        const { action, id, status } = actionButton.dataset;
        if (action === "login") return openAuthForm("login");
        if (action === "switch-auth") return openAuthForm(actionButton.dataset.mode);
        if (action === "logout") {
            state.user = null;
            localStorage.removeItem("agriconnect.user");
            toast("You have signed out.");
            return renderPage();
        }
        if (action === "account-menu") {
            const menu = document.querySelector("#account-menu");
            menu.hidden = !menu.hidden;
            return;
        }
        if (action === "close-modal") return closeModal();
        if (action === "new-request") return openRequestForm();
        if (action === "new-crop") return openCropForm();
        if (action === "new-inventory") return openInventoryForm();
        if (action === "new-user") return openUserForm();
        if (action === "quote") return openQuoteForm(id);
        if (action === "quotes") return openQuotations(id);
        if (action === "review") return openReviewForm(id, status);
        if (action === "delivery") return openDeliveryForm(id);
        if (action === "select-quote") {
            if (!state.user || state.user.role?.toLowerCase() !== "farmer") return toast("Sign in with a farmer account to accept a quotation.", "error");
            try {
                await request("farmer", "/SupplyRequest/select-quotation", { method: "POST", body: JSON.stringify({
                    quotationId: Number(id), farmerId: Number(state.user.profileId)
                }) });
                closeModal();
                toast("Quotation accepted. Your order is ready.");
                await renderPage();
            } catch (error) { toast(error.message, "error"); }
            return;
        }
        if (action === "toggle-user") {
            try {
                const active = actionButton.dataset.active === "true";
                await request("admin", `/admin/users/${encodeURIComponent(id)}/active?isActive=${active}`, { method: "PUT" });
                toast(`Member account ${active ? "activated" : "deactivated"}.`);
                await renderPage();
            } catch (error) { toast(error.message, "error"); }
        }
    });

    document.addEventListener("submit", async event => {
        if (event.target.id !== "modal-form") return;
        event.preventDefault();
        if (!state.modalSubmit) return;
        const submitButton = event.target.querySelector('[type="submit"]');
        submitButton.disabled = true;
        submitButton.dataset.label = submitButton.innerHTML;
        submitButton.innerHTML = `<span class="spinner spinner-light"></span> Saving…`;
        try {
            await state.modalSubmit(Object.fromEntries(new FormData(event.target)));
            if (!backdrop.hidden) closeModal();
        } catch (error) {
            toast(error.message || "The action could not be completed.", "error");
            submitButton.disabled = false;
            submitButton.innerHTML = submitButton.dataset.label;
        }
    });

    document.querySelector("#mobile-menu").addEventListener("click", () => {
        document.querySelector("#sidebar").classList.toggle("sidebar-open");
    });
    document.querySelector("#modal-close").addEventListener("click", closeModal);
    backdrop.addEventListener("click", event => { if (event.target === backdrop) closeModal(); });
    document.addEventListener("keydown", event => { if (event.key === "Escape" && !backdrop.hidden) closeModal(); });

    renderPage();
})();
