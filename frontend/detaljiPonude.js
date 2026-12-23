const OFFER_API_BASE = "http://localhost:5170/api/Ponuda";
const offerId = new URLSearchParams(window.location.search).get("id");

const loadingElement = document.querySelector("#offer-detail-loading");
const errorElement = document.querySelector("#offer-detail-error");
const contentElement = document.querySelector("#offer-detail-content");
const overviewElement = document.querySelector("#offer-detail-overview");

function makeElement(tag, className, text) {
    const element = document.createElement(tag);
    if (className) element.className = className;
    if (text !== undefined && text !== null) element.textContent = text;
    return element;
}

function parseDate(value) {
    if (!value) return null;
    if (typeof value === "object" && value.year && value.month && value.day) {
        return new Date(value.year, value.month - 1, value.day);
    }
    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? null : date;
}

function formatDate(value) {
    const date = parseDate(value);
    if (!date) return "Nije navedeno";
    return new Intl.DateTimeFormat("sr-RS", {
        day: "2-digit", month: "long", year: "numeric"
    }).format(date);
}

function formatPrice(value) {
    if (value === null || value === undefined || value === "") return "Nije navedena";
    const number = Number(value);
    if (!Number.isFinite(number)) return "Nije navedena";
    return `${new Intl.NumberFormat("sr-RS", { maximumFractionDigits: 0 }).format(number)} €`;
}

function getOfferStatus(offer) {
    const expiry = parseDate(offer.datumIstekaPonude);
    if (!expiry) return { label: "Datum isteka nije naveden", className: "offer-status-unknown" };
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    expiry.setHours(0, 0, 0, 0);
    return expiry < today
        ? { label: "Istekla ponuda", className: "offer-status-expired" }
        : { label: "Aktuelna ponuda", className: "offer-status-current" };
}

function createImage(url, alt) {
    const frame = makeElement("div", "offer-detail-image-frame");
    if (typeof url !== "string" || !/^https?:\/\//i.test(url.trim())) {
        frame.classList.add("offer-image-placeholder");
        frame.appendChild(makeElement("span", "", "Fotografija ponude nije dostupna"));
        return frame;
    }
    const image = makeElement("img", "offer-detail-image");
    image.src = url.trim();
    image.alt = alt || "Fotografija turističke ponude";
    image.addEventListener("error", () => {
        frame.replaceChildren(makeElement("span", "", "Fotografija trenutno nije dostupna"));
        frame.classList.add("offer-image-placeholder");
    }, { once: true });
    frame.appendChild(image);
    return frame;
}

function addFact(container, label, value) {
    const fact = makeElement("div", "offer-detail-fact");
    fact.append(
        makeElement("span", "offer-detail-fact-label", label),
        makeElement("strong", "offer-detail-fact-value", value || "Nije navedeno")
    );
    container.appendChild(fact);
}

function createInfoLine(label, value, href) {
    const line = makeElement("p", "offer-info-line");
    line.appendChild(makeElement("span", "offer-info-label", label));
    if (href && value) {
        const link = makeElement("a", "offer-info-value", value);
        link.href = href;
        line.appendChild(link);
    } else {
        line.appendChild(makeElement("strong", "offer-info-value", value || "Nije navedeno"));
    }
    return line;
}

function renderOverview(offer) {
    const copy = makeElement("div", "offer-detail-copy");
    const status = getOfferStatus(offer);
    const badges = makeElement("div", "offer-detail-badges");
    badges.appendChild(makeElement("span", `offer-status ${status.className}`, status.label));
    badges.appendChild(makeElement("span", "offer-id-badge", `Ponuda #${offer.id}`));

    copy.append(
        makeElement("p", "detail-eyebrow", "IZDVOJENA TURISTIČKA PONUDA"),
        makeElement("h1", "offer-detail-title", offer.naziv || "Ponuda bez naziva"),
        makeElement("p", "offer-detail-destination", [offer.nazivDestinacije, offer.drzavaDestinacije].filter(Boolean).join(" · ") || "Destinacija nije povezana")
    );
    if (offer.opis) copy.appendChild(makeElement("p", "offer-detail-description", offer.opis));

    const pricePanel = makeElement("div", "offer-detail-price-panel");
    pricePanel.append(
        makeElement("span", "offer-price-caption", "Cena ponude"),
        makeElement("strong", "offer-detail-price", formatPrice(offer.cena))
    );

    const facts = makeElement("div", "offer-detail-facts");
    addFact(facts, "Datum objave", formatDate(offer.datumObjavePonude));
    addFact(facts, "Datum isteka", formatDate(offer.datumIstekaPonude));

    copy.append(badges, pricePanel, facts);
    overviewElement.replaceChildren(createImage(offer.slikaUrl, offer.naziv), copy);
    document.title = `${offer.naziv || "Ponuda"} | Grupna putovanja`;
}

function renderDestination(offer) {
    const container = document.querySelector("#offer-destination-info");
    if (!offer.nazivDestinacije && !offer.drzavaDestinacije) {
        container.appendChild(makeElement("p", "offer-panel-empty", "Za ovu ponudu nije pronađena povezana destinacija."));
        return;
    }
    container.append(
        createInfoLine("Destinacija", offer.nazivDestinacije),
        createInfoLine("Država", offer.drzavaDestinacije)
    );
}

function renderAgency(offer) {
    const container = document.querySelector("#offer-agency-info");
    if (!offer.nazivAgencije) {
        container.appendChild(makeElement("p", "offer-panel-empty", "Za ovu ponudu nije pronađena turistička agencija preko veze PROMOVISE."));
        return;
    }
    container.appendChild(makeElement("h3", "offer-agency-detail-name", offer.nazivAgencije));
    if (offer.opisAgencije) container.appendChild(makeElement("p", "offer-agency-description", offer.opisAgencije));
    container.append(
        createInfoLine("Adresa", offer.adresaAgencije),
        createInfoLine("Telefon", offer.telefonAgencije, offer.telefonAgencije ? `tel:${offer.telefonAgencije}` : null),
        createInfoLine("E-pošta", offer.emailAgencije, offer.emailAgencije ? `mailto:${offer.emailAgencije}` : null),
        createInfoLine("Ocena", offer.ocenaAgencije == null ? null : `${offer.ocenaAgencije} / 5`)
    );
}

async function loadOffer() {
    if (!offerId || !/^\d+$/.test(offerId)) {
        throw new Error("ID ponude nedostaje ili nije ispravan. Vrati se na stranicu Ponude i izaberi ponudu.");
    }

    const response = await fetch(`${OFFER_API_BASE}/PronadjiPonudu/${encodeURIComponent(offerId)}`);
    if (!response.ok) {
        const body = await response.text();
        throw new Error(body || `Server je vratio HTTP ${response.status}.`);
    }

    const offer = await response.json();
    if (!offer || !offer.id) throw new Error("Tražena ponuda nije pronađena.");

    renderOverview(offer);
    renderDestination(offer);
    renderAgency(offer);
    loadingElement.hidden = true;
    contentElement.hidden = false;
}

loadOffer().catch(error => {
    console.error("Greška pri učitavanju ponude:", error);
    loadingElement.hidden = true;
    errorElement.textContent = error.message || "Ponuda trenutno nije dostupna.";
    errorElement.hidden = false;
});
