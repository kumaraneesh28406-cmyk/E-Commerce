var dataTable;

$(document).ready(function () {
    loadDataTable();
})

function loadDataTable() {
    dataTable = $('#userTable').DataTable({
        "ajax": {
            "url": "/Admin/User/GetAll"
        },
        "columns": [
            { "data": "name", "width": "10%" },
            { "data": "email", "width": "15%" },
            { "data": "phoneNumbers", "width": "10%" },
            { "data": "company.name", "width": "10%" },
            { "data": "role", "width": "5%" },
            {
                "data": {
                    id: "id",
                    lockoutEnd: "lockoutEnd"
                },
                "render": function (data) {
                    var today = new Date().getTime();
                    var lockOut = new Date(data.lockoutEnd).getTime();
                    if (lockOut > today) {
                        //User Locked
                        return `
                         <div class="text-center">
                         <a class="btn btn-success" onclick=LockUnlock('${data.id}')>Unlock</a>

                         </div>
                        `;
                    }
                    else {
                        //User Unlocked
                        return `
                         <div class="text-center">
                         <a class="btn btn-danger" onclick=LockUnlock('${data.id}')>Lock</a>
                         </div>
                        `;
                    }                    
                }                
            },
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                    <a href="/Admin/User/Upsert/${data}" class="btn btn-info">
                    <i class="fas fa-edit"></i>
                    </a>
                    `;
                }
            }
        ]
    })
}

function LockUnlock(id) {

    $.ajax({
        url: "/Admin/User/LockUnlock",
        type: "POST",
        data: JSON.stringify(id),
        contentType: "application/json",
        success: function (data) {
            if (data.success) {
                toastr.success(data.message);
                dataTable.ajax.reload();
            }
            else {
                toastr.error(data.message);
            }
        }
    })
}
