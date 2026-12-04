/* =========================================================
   Bajaj Finserv Portfolio - main.js
   1 Product data   2 Render cards   3 Filters   4 Modal
   5 EMI calculator 6 Navigation     7 Scroll effects
   ========================================================= */
"use strict";

// Tells CSS that JavaScript is running (used by scroll animations)
document.documentElement.classList.add("js");

/* ---------- 1. PRODUCT DATA ----------
   To add or edit a product, change this array only.
   Figures are indicative - always verify on bajajfinserv.in */
const products = [
  {
    id: "personal-loan",
    name: "Personal Loan",
    category: "loans",
    icon: "💼",
    tag: "Loan",
    short: "Flexible funds for weddings, travel, medical needs, home renovation or debt consolidation.",
    stat: "Loan amount: <strong>up to ₹55 Lakh</strong>",
    description: "An unsecured loan you can use for almost any personal need, with a quick digital application and minimal documents.",
    features: [
      "Borrow up to ₹55 lakh for tenures up to 8 years",
      "No collateral required",
      "Minimal documentation and digital process",
      "Flexi loan facility to withdraw and prepay as needed"
    ],
    suitedFor: "Salaried and self-employed individuals who need money fast for personal expenses.",
    link: "https://www.bajajfinserv.in/personal-loan"
  },
  {
    id: "business-loan",
    name: "Business Loan",
    category: "loans",
    icon: "🏪",
    tag: "Loan",
    short: "Working capital and growth funding for traders, retailers, manufacturers and service providers.",
    stat: "For: <strong>MSMEs and self-employed</strong>",
    description: "Funding to expand your business, manage cash flow, buy stock or upgrade equipment, without lengthy paperwork.",
    features: [
      "Funds for working capital, expansion or equipment",
      "Partnership firms, private limited companies and self-employed individuals can apply",
      "Flexible repayment tenures",
      "Online application and tracking"
    ],
    suitedFor: "Small and medium business owners looking to grow or smooth out cash flow.",
    link: "https://www.bajajfinserv.in/business-loan"
  },
  {
    id: "home-loan",
    name: "Home Loan",
    category: "loans",
    icon: "🏠",
    tag: "Loan",
    short: "Finance to buy, build or renovate your home with long repayment tenures.",
    stat: "Offered by: <strong>Bajaj Housing Finance</strong>",
    description: "A long-term loan to purchase or construct a house, with digital sanction and a balance transfer option to lower your existing rate.",
    features: [
      "Long tenures keep monthly EMIs manageable",
      "Instant digital sanction letter after applying online",
      "Balance transfer and top-up options",
      "Available for salaried and self-employed applicants"
    ],
    suitedFor: "First-time buyers and families upgrading to a bigger home.",
    link: "https://www.bajajfinserv.in/home-loan"
  },
  {
    id: "gold-loan",
    name: "Gold Loan",
    category: "loans",
    icon: "🪙",
    tag: "Loan",
    short: "Get quick money against your gold jewellery while your gold stays safe.",
    stat: "Loan amount: <strong>up to ₹2 Crore</strong>",
    description: "Pledge eligible gold jewellery to receive funds quickly, with flexible repayment options and complimentary gold insurance.",
    features: [
      "Loan from ₹5,000 up to ₹2 crore against eligible gold",
      "Quick approval and processing",
      "Complimentary insurance on pledged gold",
      "Choose your repayment frequency"
    ],
    suitedFor: "Anyone needing short-term funds without selling their gold.",
    link: "https://www.bajajfinserv.in/gold-loan"
  },
  {
    id: "loan-against-property",
    name: "Loan Against Property",
    category: "loans",
    icon: "🏢",
    tag: "Loan",
    short: "Unlock the value of your residential or commercial property for big financial goals.",
    stat: "Type: <strong>Secured, high-value loan</strong>",
    description: "Borrow a large amount by mortgaging your property, usually at a lower rate than unsecured loans and with a longer tenure.",
    features: [
      "Higher loan amounts than unsecured loans",
      "Long repayment tenures",
      "Use funds for business, education, wedding or medical needs",
      "You continue to use your property"
    ],
    suitedFor: "Property owners with large funding needs such as business expansion or education.",
    link: "https://www.bajajfinserv.in/loan-against-property"
  },
  {
    id: "fixed-deposit",
    name: "Fixed Deposit",
    category: "investments",
    icon: "📈",
    tag: "Investment",
    short: "Grow your savings with assured returns over a tenure of your choice.",
    stat: "Returns: <strong>up to 7.75% p.a.</strong>",
    description: "A safe investment where you deposit a lump sum for a fixed period and earn interest at a rate set when you invest.",
    features: [
      "Assured returns up to 7.75% p.a. (rate depends on tenure and category)",
      "Choose a tenure to match your goal",
      "Online FD calculator to plan returns",
      "Manage your deposit from the app"
    ],
    suitedFor: "Savers who want predictable, low-risk growth, including retirees.",
    link: "https://www.bajajfinserv.in/investments/fixed-deposit"
  },
  {
    id: "insurance",
    name: "Insurance",
    category: "insurance",
    icon: "🛡️",
    tag: "Insurance",
    short: "Health, car, life and pocket insurance plans from trusted insurers to protect what matters.",
    stat: "Covers: <strong>Health, Car, Life, Pocket</strong>",
    description: "Compare and buy insurance from multiple partners, including Bajaj General Insurance and Bajaj Life Insurance, in one place.",
    features: [
      "Health, car, life and travel cover",
      "Low-cost pocket insurance for everyday risks",
      "Compare plans from several insurers",
      "Buy and manage policies online"
    ],
    suitedFor: "Individuals and families who want financial protection against unexpected events.",
    link: "https://www.bajajfinserv.in/insurance"
  }
];

/* ---------- 2. RENDER PRODUCT CARDS ---------- */
const grid = document.getElementById("productGrid");

function renderProducts() {
  // map() turns every product object into a block of HTML; join() glues them together
  grid.innerHTML = products.map(p => `
    <article class="card reveal" data-category="${p.category}">
      <div class="card-icon" aria-hidden="true">${p.icon}</div>
      <span class="card-tag">${p.tag}</span>
      <h3>${p.name}</h3>
      <p>${p.short}</p>
      <div class="card-stat">${p.stat}</div>
      <button class="card-btn" data-id="${p.id}" aria-haspopup="dialog">View details →</button>
    </article>
  `).join("");
  observeReveals();
}

/* ---------- 3. FILTER BUTTONS ---------- */
const filterButtons = document.querySelectorAll(".filter-btn");

filterButtons.forEach(btn => {
  btn.addEventListener("click", () => {
    const filter = btn.dataset.filter;
    filterButtons.forEach(b => b.classList.toggle("active", b === btn));
    document.querySelectorAll(".card").forEach(card => {
      const show = filter === "all" || card.dataset.category === filter;
      card.classList.toggle("hide", !show);
    });
  });
});

/* ---------- 4. MODAL ---------- */
const modal = document.getElementById("modal");
let lastFocused = null; // remember which button opened the modal

function openModal(id) {
  const p = products.find(item => item.id === id);
  if (!p) return;
  lastFocused = document.activeElement;
  document.getElementById("modalIcon").textContent = p.icon;
  document.getElementById("modalTitle").textContent = p.name;
  document.getElementById("modalTag").textContent = p.tag;
  document.getElementById("modalDesc").textContent = p.description;
  document.getElementById("modalFor").textContent = p.suitedFor;
  document.getElementById("modalFeatures").innerHTML = p.features.map(f => `<li>${f}</li>`).join("");
  document.getElementById("modalLink").href = p.link;
  modal.hidden = false;
  document.body.style.overflow = "hidden"; // stop background scrolling
  modal.querySelector(".modal-close").focus();
}

function closeModal() {
  modal.hidden = true;
  document.body.style.overflow = "";
  if (lastFocused) lastFocused.focus();
}

// One listener on the grid handles every "View details" button (event delegation)
grid.addEventListener("click", e => {
  const btn = e.target.closest(".card-btn");
  if (btn) openModal(btn.dataset.id);
});
modal.addEventListener("click", e => { if (e.target.hasAttribute("data-close")) closeModal(); });
document.addEventListener("keydown", e => { if (e.key === "Escape" && !modal.hidden) closeModal(); });

/* ---------- 5. EMI CALCULATOR ----------
   Formula: EMI = P x r x (1+r)^n / ((1+r)^n - 1)
   P = principal, r = monthly rate (annual / 12 / 100), n = months */
const amountEl = document.getElementById("amount");
const rateEl = document.getElementById("rate");
const tenureEl = document.getElementById("tenure");

// Formats numbers the Indian way, e.g. 1000000 -> ₹10,00,000
const formatINR = n => "₹" + Math.round(n).toLocaleString("en-IN");

function calculateEMI() {
  const P = Number(amountEl.value);
  const annualRate = Number(rateEl.value);
  const months = Number(tenureEl.value) * 12;
  const r = annualRate / 12 / 100;

  const emi = r === 0
    ? P / months
    : (P * r * Math.pow(1 + r, months)) / (Math.pow(1 + r, months) - 1);

  const total = emi * months;
  const interest = total - P;

  document.getElementById("amountOut").textContent = formatINR(P);
  document.getElementById("rateOut").textContent = annualRate + "%";
  document.getElementById("tenureOut").textContent = tenureEl.value + (tenureEl.value === "1" ? " year" : " years");
  document.getElementById("emiValue").textContent = formatINR(emi);
  document.getElementById("principalValue").textContent = formatINR(P);
  document.getElementById("interestValue").textContent = formatINR(interest);
  document.getElementById("totalValue").textContent = formatINR(total);
  document.getElementById("principalBar").style.width = (P / total * 100).toFixed(1) + "%";
}

[amountEl, rateEl, tenureEl].forEach(el => el.addEventListener("input", calculateEMI));

/* ---------- 6. NAVIGATION ---------- */
const header = document.getElementById("header");
const navToggle = document.getElementById("navToggle");
const navMenu = document.getElementById("navMenu");
const navLinks = navMenu.querySelectorAll("a");

function setMenu(open) {
  navMenu.classList.toggle("open", open);
  navToggle.setAttribute("aria-expanded", String(open));
  navToggle.setAttribute("aria-label", open ? "Close menu" : "Open menu");
}
navToggle.addEventListener("click", () => setMenu(!navMenu.classList.contains("open")));
navLinks.forEach(link => link.addEventListener("click", () => setMenu(false)));

/* ---------- 7. SCROLL EFFECTS ---------- */
const toTop = document.getElementById("toTop");
const sections = document.querySelectorAll("main section[id]");

window.addEventListener("scroll", () => {
  header.classList.toggle("scrolled", window.scrollY > 10);
  toTop.hidden = window.scrollY < 600;

  // Highlight the nav link of the section currently in view
  let current = "";
  sections.forEach(sec => { if (window.scrollY >= sec.offsetTop - 120) current = sec.id; });
  navLinks.forEach(a => a.classList.toggle("active", a.getAttribute("href") === "#" + current));
}, { passive: true });

toTop.addEventListener("click", () => window.scrollTo({ top: 0, behavior: "smooth" }));

// Fade-in elements as they enter the screen
let revealObserver;
function observeReveals() {
  if (!("IntersectionObserver" in window)) {
    document.querySelectorAll(".reveal").forEach(el => el.classList.add("visible"));
    return;
  }
  revealObserver = revealObserver || new IntersectionObserver((entries, obs) => {
    entries.forEach(entry => {
      if (entry.isIntersecting) { entry.target.classList.add("visible"); obs.unobserve(entry.target); }
    });
  }, { threshold: 0.12 });
  document.querySelectorAll(".reveal:not(.visible)").forEach(el => revealObserver.observe(el));
}

// Count-up numbers in the hero
function animateCounters() {
  document.querySelectorAll("[data-count]").forEach(el => {
    const target = Number(el.dataset.count);
    const suffix = el.dataset.suffix || "";
    let n = 0;
    const step = Math.max(1, Math.ceil(target / 40));
    const timer = setInterval(() => {
      n = Math.min(n + step, target);
      el.textContent = n + suffix;
      if (n >= target) clearInterval(timer);
    }, 30);
  });
}

/* ---------- START ---------- */
document.querySelectorAll(".section-head, .why-card, .faq details, .calc > *").forEach(el => el.classList.add("reveal"));
renderProducts();
calculateEMI();
animateCounters();
observeReveals();
