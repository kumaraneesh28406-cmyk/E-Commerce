
$(document).ready(function () {
    loadDataTable();
})

function loadDataTable() {
    var dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/Category/GetAll"
        },
        "columns": [
            { "data": "name", "width": "60%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                    <a href="/Admin/Category/Upsert/${data}" class="btn btn-info">
                    <i class="fas fa-edit"></i>
                    </a>
                     <button class="btn btn-danger" onclick=Delete("/Admin/Category/Delete/${data}")>
                    <i class="fas fa-trash-alt"></i>
                    </button>
                    </div>
                    `;
                }
                }
        ]
    })
}

function Delete(url) {
    swal({
        title: "Want to delete data??",
        text: "Delete Information!!!",
        icon: "warning",
        buttons: true,
        dangerModel: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        dataTable.ajax.reload();
                        toastr.success(data.message);
                    }
                    else {
                        toastr.error(data.message);
                    }
                }
            })
        }
    })
}