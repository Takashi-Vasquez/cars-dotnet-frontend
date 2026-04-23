const CarsPage = (() => {

    function create() {
        window.location.href = "/Cars/Form";
    }

    function edit(id) {
        window.location.href = `/Cars/Form/${id}`;
    }

    function details(id) {
        window.location.href = `/Cars/Details/${id}`;
    }

    function confirmDelete(id) {

        UIModal.open({
            title: "Eliminar Auto",
            message: "¿Deseas eliminar este auto?",
            onConfirm: function () {
                window.location.href = `/Cars/Delete/${id}`;
            }
        });

    }

    return {
        create,
        edit,
        details,
        delete: confirmDelete
    };

})();