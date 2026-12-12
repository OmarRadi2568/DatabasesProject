// Small page behaviours shared by the site.

// A profile picture whose file is missing is replaced by the member's initials (same round shape).
(function () {
  function fallback(img) {
    var name = (img.getAttribute('alt') || '').replace(/^Profile picture of\s*/i, '');
    var initials = name.split(/\s+/).filter(Boolean).slice(0, 2).map(function (p) { return p[0].toUpperCase(); }).join('');
    var box = document.createElement('div');
    box.className = img.classList.contains('avatar-img') ? 'avatar'
      : img.className + (img.classList.contains('profile-pic') ? ' profile-pic-fallback mx-auto' : ' avatar-initials');
    box.setAttribute('aria-hidden', 'true');
    box.textContent = initials || '?';
    img.replaceWith(box);
  }
  document.querySelectorAll('img.summary-avatar, img.profile-pic, img.avatar-img').forEach(function (img) {
    if (img.complete && img.naturalWidth === 0) fallback(img);
    else img.addEventListener('error', function () { fallback(img); }, { once: true });
  });
})();

// Show / hide password: every password field gets an eye button inside the field.
(function () {
  var eye = '<svg aria-hidden="true" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></svg>';
  var eyeOff = '<svg aria-hidden="true" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M3 3l18 18"/><path d="M10.6 5.1A10.7 10.7 0 0 1 12 5c6.4 0 10 7 10 7a17.6 17.6 0 0 1-3.2 4.2M6.6 6.6A17.4 17.4 0 0 0 2 12s3.6 7 10 7a10.5 10.5 0 0 0 4.4-1"/><path d="M9.9 9.9a3 3 0 0 0 4.2 4.2"/></svg>';
  document.querySelectorAll('input[type="password"]').forEach(function (input) {
    var wrap = document.createElement('div');
    wrap.className = 'pw-field';
    input.parentNode.insertBefore(wrap, input);
    wrap.appendChild(input);
    var btn = document.createElement('button');
    btn.type = 'button';
    btn.className = 'pw-toggle';
    btn.setAttribute('aria-label', 'Show password');
    btn.setAttribute('aria-pressed', 'false');
    btn.innerHTML = eye;
    btn.addEventListener('click', function () {
      var show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      btn.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
      btn.setAttribute('aria-pressed', show ? 'true' : 'false');
      btn.innerHTML = show ? eyeOff : eye;
      input.focus();
    });
    wrap.appendChild(btn);
    // The password is hidden again whenever the form is sent, so a cached page never keeps it visible.
    if (input.form) input.form.addEventListener('submit', function () { input.type = 'password'; });
  });
})();

// A select marked data-refresh reloads the dependent lists of its form by clicking the form's
// [data-refresh-button] (a submit button that is hidden when JavaScript runs).
document.querySelectorAll('form [data-refresh-button]').forEach(function (button) {
    button.classList.add('d-none');
    button.form.querySelectorAll('[data-refresh]').forEach(function (el) {
        el.addEventListener('change', function () { button.click(); });
    });
});

// A form with data-confirm asks before it is sent.
document.querySelectorAll('form[data-confirm]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
        if (!window.confirm(form.getAttribute('data-confirm'))) e.preventDefault();
    });
});

// A POST form is sent only once: a double-click does not submit it twice.
// (Registered after data-confirm, so a cancelled confirm does not count as sent.)
document.querySelectorAll('form[method="post"]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
        if (e.defaultPrevented) return;
        if (form.dataset.sent === '1') { e.preventDefault(); return; }
        form.dataset.sent = '1';
    });
});
// Returning with the browser's Back button shows the page from cache: allow sending again.
window.addEventListener('pageshow', function () {
    document.querySelectorAll('form[data-sent]').forEach(function (f) { delete f.dataset.sent; });
});

// Decision forms: comments are required unless the decision is Approved.
document.querySelectorAll('form[data-decision]').forEach(function (form) {
    var comments = form.querySelector('textarea[name="Comments"]');
    var hint = form.querySelector('[data-comments-hint]');
    function update() {
        var picked = form.querySelector('input[name="Decision"]:checked');
        var required = picked && picked.value !== 'Approved';
        comments.required = !!required;
        if (hint) hint.textContent = required ? 'Required: explain the reason or what must change.' : 'Optional for an approval.';
    }
    form.querySelectorAll('input[name="Decision"]').forEach(function (r) { r.addEventListener('change', update); });
    update();
});

// Add course: show only the Core or the Elective details, following the chosen course type.
document.querySelectorAll('form[data-type-form]').forEach(function (form) {
    var groups = form.querySelectorAll('[data-show-for]');
    function update() {
        var picked = form.querySelector('input[name="CourseType"]:checked');
        groups.forEach(function (g) { g.hidden = !picked || g.getAttribute('data-show-for') !== picked.value; });
    }
    form.querySelectorAll('input[name="CourseType"]').forEach(function (r) { r.addEventListener('change', update); });
    update();
});

// Curriculum map: switch between the matrix and the table view on the same page (both show without JavaScript).
document.querySelectorAll('[data-view-toggle]').forEach(function (toggle) {
    var views = document.querySelectorAll('[data-view]');
    function update() {
        var picked = toggle.querySelector('input:checked');
        views.forEach(function (v) { v.hidden = !!picked && v.getAttribute('data-view') !== picked.value; });
    }
    toggle.querySelectorAll('input').forEach(function (r) { r.addEventListener('change', update); });
    update();
});

// Record assessment: the mapping list shows only the mappings of the chosen ILO, with a hint when there are none.
document.querySelectorAll('form[data-assessment-form]').forEach(function (form) {
    var ilo = form.querySelector('select[name="IloCode"]');
    var mapping = form.querySelector('select[name="MappingId"]');
    var hint = form.querySelector('[data-no-mapping]');
    var options = Array.prototype.slice.call(mapping.querySelectorAll('option[data-ilo]'));
    function update() {
        var shown = 0;
        options.forEach(function (o) {
            var match = !!ilo.value && o.getAttribute('data-ilo') === ilo.value;
            o.hidden = !match; o.disabled = !match;
            if (match) shown++;
            if (!match && o.selected) mapping.value = '';
        });
        if (shown === 1 && !mapping.value) options.filter(function (o) { return !o.disabled; })[0].selected = true;
        if (hint) hint.hidden = !ilo.value || shown > 0;
        mapping.disabled = !ilo.value || shown === 0;
    }
    ilo.addEventListener('change', update);
    update();
});

// Component 4: a form with data-switch="FieldName" shows only the [data-show-for] groups that match the
// chosen radio value of that field (initiative type, training mode). Everything shows without JavaScript.
document.querySelectorAll('form[data-switch]').forEach(function (form) {
    var name = form.getAttribute('data-switch');
    var groups = form.querySelectorAll('[data-show-for]');
    function update() {
        var picked = form.querySelector('input[name="' + name + '"]:checked');
        groups.forEach(function (g) { g.hidden = !picked || g.getAttribute('data-show-for') !== picked.value; });
    }
    form.querySelectorAll('input[name="' + name + '"]').forEach(function (r) { r.addEventListener('change', update); });
    update();
});

// Selects marked data-autosubmit send their form when changed (replaces inline onchange, which the CSP blocks).
document.addEventListener("change", function (e) {
    var t = e.target;
    if (t && t.hasAttribute && t.hasAttribute("data-autosubmit") && t.form) t.form.submit();
});
