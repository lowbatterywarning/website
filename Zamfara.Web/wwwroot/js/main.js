/* ============================================================
   School Site — Main JavaScript
   ============================================================ */

document.addEventListener("DOMContentLoaded", function () {

  // ---- Mobile hamburger toggle (with animated X) ----
  const hamburger = document.querySelector(".hamburger");
  const nav = document.querySelector(".main-nav");

  const more = nav.querySelector("details");
  function setMenu(open) {
    nav.classList.toggle("open", open);
    hamburger.setAttribute("aria-expanded", String(open));
    if (!open) more.open = false;
  }
  hamburger.addEventListener("click", () => setMenu(!nav.classList.contains("open")));
  document.addEventListener("click", event => {
    if (!more.contains(event.target)) more.open = false;
    if (!hamburger.contains(event.target) &&
        (!nav.contains(event.target) || event.target.closest("a"))) setMenu(false);
  });
  document.addEventListener("keydown", event => {
    if (event.key !== "Escape") return;
    if (more.open) {
      more.open = false;
      more.querySelector("summary").focus();
    } else if (nav.classList.contains("open")) {
      setMenu(false);
      hamburger.focus();
    }
  });
  document.addEventListener("focusin", event => {
    if (!more.contains(event.target)) more.open = false;
    if (!nav.contains(event.target) && event.target !== hamburger) setMenu(false);
  });

  // ---- Calendar tables: tag cells with column labels for mobile card layout ----
  document.querySelectorAll(".cal-table").forEach(function (table) {
    const headers = Array.from(table.querySelectorAll("thead th")).map(function (th) {
      return th.textContent.trim();
    });
    table.querySelectorAll("tbody tr").forEach(function (row) {
      row.querySelectorAll("td").forEach(function (td, i) {
        if (headers[i]) {
          td.setAttribute("data-label", headers[i]);
        }
      });
    });
  });

  // ---- Highlight current page in nav ----
  // Compare full paths so trailing slashes (e.g. /about/) still match.
  var currentPath = window.location.pathname.replace(/\/+$/, "");
  const navLinks = document.querySelectorAll(".main-nav a");

  navLinks.forEach(function (link) {
    let linkPath = "";
    try {
      linkPath = new URL(link.href).pathname.replace(/\/+$/, "");
    } catch (e) {
      linkPath = link.getAttribute("href") || "";
    }
    if (linkPath === currentPath) {
      link.setAttribute("aria-current", "page");
    }
  });

  // ---- Smooth scroll for anchor links (already handled by CSS scroll-behavior) ----
  // No additional code needed — CSS `scroll-behavior: smooth` handles this.

});
