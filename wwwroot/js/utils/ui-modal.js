const UIModal = (() => {

    let actionCallback = null;

    function open({ title, message, onConfirm }) {

        document.getElementById("confirmTitle").innerText = title || "Confirmación";
        document.getElementById("confirmMessage").innerText = message || "¿Estás seguro?";

        actionCallback = onConfirm;

        const btn = document.getElementById("confirmActionBtn");

        btn.onclick = function () {
            if (actionCallback) actionCallback();
            close();
        };

        document.getElementById("confirmModal").classList.add("is-active");
    }

    function close() {
        document.getElementById("confirmModal").classList.remove("is-active");
        actionCallback = null;
    }

    return {
        open,
        close
    };

})();