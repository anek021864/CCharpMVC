
function bindData() {

    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Administrator/GetDataMember", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(""), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        sync: true,
        beforeSend: function () {
            Swal.fire({
                title: "Download data!",
                html: "Please wait",
                timerProgressBar: true,
                didOpen: () => {
                    Swal.showLoading();
                }

            });
        },
        success: function (response) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้

            var dom = "<'row'<'col-2'l><'col-2'B><'col-8'f>>" +
                "<'row'<'col-12'tr>>" +
                "<'row'<'col-2'i><'col-2'><'col-8'p>>";
            var table1 = $('#tbMember').DataTable({
                layout: {
                    topStart: {
                        buttons: [
                            {

                                extend: 'excel',
                                title: 'Job Request',
                            }
                        ]
                    }
                },
                //responsive: true,
                orderable: false,
                destroy: true,
                autoWidth: false,
                data: response,
                columnDefs: [
                    {
                        targets: 0,
                        // title: "#",
                        width: "3%",
                        data: function (row, type, val, meta) {
                            return meta.row + meta.settings._iDisplayStart + 1;
                        }
                    },
                    {
                        targets: 1,
                        // title: "IT Asset",
                        width: "8%",
                        data: function (row, type, val, meta) {
                            return row.userId;
                        }
                    },
                    {
                        targets: 2,
                        // title: "IT Asset",
                        width: "8%",
                        data: function (row, type, val, meta) {
                            return row.gender;
                        }
                    },
                    {
                        targets: 3,
                        // title: "IT Asset",
                        //width: "20%",
                        data: function (row, type, val, meta) {
                            return row.firstname;
                        }
                    },
                    {
                        targets: 4,
                        // title: "Rent by",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.lastname;
                        }
                    },
                    {
                        targets: 5,
                        //title: "Tell",
                        width: "10%",
                        data: function (row, type, val, meta) {
                            return row.brand;
                        }
                    },
                    {
                        targets: 6,
                        // title: "Target return",
                        width: "10%",
                        data: function (row, type, val, meta) {
                            return row.dept;
                        }
                    }, 
                    {
                        targets: 7,
                        width: "5%",
                        "data": function (row, type, val, meta) {
                            return "<button type='button' class='btn btn-primary btn-sm'  onclick='editMembet(" + '"' + row.userId + '"' + ");'><i class='fa fa-edit'></i> Edit</button>";
                        }
                    }
                    

                ],
            });
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });

}

function getDivision() {
    var data = [];
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Administrator/GetDivision", // URL ของ API endpoint ที่ต้องการเรียกใช้
       // data: JSON.stringify(empNo), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        async: false,
        beforeSend: function () {
            Swal.fire({
                title: "Download data!",
                html: "Please wait",
                timerProgressBar: true,
                didOpen: () => {
                    Swal.showLoading();
                }
            });
        },
        success: function (response) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้
            //selWc
            Swal.close()
            data = response;
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
    return data;
    
}

function getDepartment(div) {
    var data = [];
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Administrator/GetDepartment", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(div), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        async: false,
        beforeSend: function () {
            Swal.fire({
                title: "Download data!",
                html: "Please wait",
                timerProgressBar: true,
                didOpen: () => {
                    Swal.showLoading();
                }
            });
        },
        success: function (response) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้
            
            data = response;
            //selWc
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
    return data;
}

function getWorkCenter(dept) {
    var data = [];
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Administrator/GetWorkCenter", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(dept), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        async: false,
        beforeSend: function () {
            Swal.fire({
                title: "Download data!",
                html: "Please wait",
                timerProgressBar: true,
                didOpen: () => {
                    Swal.showLoading();
                }
            });
        },
        success: function (response) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้
            data = response;

           
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
    return data;
}
function editMembet(empNo) {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Administrator/GetDataMember", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(empNo), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        sync: true,
        beforeSend: function () {
            Swal.fire({
                title: "Download data!",
                html: "Please wait",
                timerProgressBar: true,
                didOpen: () => {
                    Swal.showLoading();
                }
            });
        },
        success: function (response) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้
          
            $("#txtEmpNo").val(empNo);
            $("#selGebder").val(response[0].gender);
            $("#txtFirstName").val(response[0].firstname);
            $("#txtLastName").val(response[0].lastname);
            //$("#txtTel").val(response[0].tel);
            $("#txtEmail").val(response[0].mail);

            var div = getDivision();
            $("#selDiv").empty();
            $.each(div, function (div, value) {

                $("#selDiv").append('<option value=' + value.divCode + '>' + value.divName + '</option>');

            });
            $("#selDiv").val(response[0].div);


            var dep = getDepartment($("#selDiv").val());
            $("#selDept").empty();
            $.each(dep, function (dep, value) {

                $("#selDept").append('<option value=' + value.depCode + '>' + value.depName + '</option>');

            });
            $("#selDept").val(response[0].dept);

            var wc = getWorkCenter($("#selDept").val());
            $("#selWc").empty();
            $.each(wc, function (wc, value) {

                $("#selWc").append('<option value=' + value.wcCode + '>' + value.wcName + '</option>');

            });
            $("#selWc").val(response[0].workcenter);

            $("#selBrand").val(response[0].brand);
            

            //selWc
            $('#modalEditMember').modal('show');
            //selGebder
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
    validationEdit();
}

function validationEdit() {
    $('#modalEditMember').validate({
        rules: {
            txtEmpNo: {
                required: true,
                //email: true,
            },
            selGebder: {
                required: true,
                //email: true,
            },
            txtFirstName: {
                required: true
            },
            txtLastName: {
                required: true
            },
            txtEmail: {
                required: true
            },
            selDiv: {
                required: true
            },
            selDept: {
                required: true
            },
            selWc: {
                required: true,
            },
            selBrand: {
                required: true,

            },

        },
        messages: {
            txtEmpNo: {
                required: "Please enter Employee number",
            },
            selGebder: {
                required: "Please select Gender",
            },
            txtFirstName: {
                required: "Please enter First Name",
            },
            txtLastName: {
                required: "Please enter Last Name",
            },
            txtEmail: {
                required: "Please enter E-mail",
            },
            selDiv: {
                required: "Please select Divsion",
            },
            selDept: {
                required: "Please select Department",
            },
            selWc: {
                required: "Please enter Variable Cost",
            },
            selBrand: {
                required: "Please select Band",

            },
            //selStatusA: {
            //    required: "Please select status",
            //},
            //password: {
            //    required: "Please provide a password",
            //    minlength: "Your password must be at least 5 characters long"
            //},
            //terms: "Please accept our terms"
        },
        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.input-group').append(error);
            //if (element.is(":radio")) {
            //    error.appendTo(element.parents('.container'));
            //}
            //else { // This is the default behavior 
            //    error.insertAfter(element);
            //}
        },
        highlight: function (element, errorClass, validClass) {
            $(element).addClass('is-invalid');
        },
        unhighlight: function (element, errorClass, validClass) {
            $(element).removeClass('is-invalid');
        }
    });
}

function validationAdd() {
    $('#modalAddMember').validate({
        rules: {
            txtEmpNoA: {
                required: true,
                //email: true,
            },
            selGebderA: {
                required: true,
                //email: true,
            },
            txtFirstNameA: {
                required: true
            },
            txtLastNameA: {
                required: true
            },
            txtEmailA: {
                required: true
            },
            selDivA: {
                required: true
            },
            selDeptA: {
                required: true
            },
            selWcA: {
                required: true,
            },
            selBrandA: {
                required: true,

            },
           
        },
        messages: {
            txtEmpNoA: {
                required: "Please enter Employee number",
            },
            selGebderA: {
                required: "Please select Gender",
            },
            txtFirstNameA: {
                required: "Please enter First Name",
            },
            txtLastNameA: {
                required: "Please enter Last Name",
            },
            txtEmailA: {
                required: "Please enter E-mail",
            },
            selDivA: {
                required: "Please select Divsion",
            },
            selDeptA: {
                required: "Please select Department",
            },
            selWcA: {
                required: "Please enter Variable Cost",
            },
            selBrandA: {
                required: "Please select Band",

            },
            //selStatusA: {
            //    required: "Please select status",
            //},
            //password: {
            //    required: "Please provide a password",
            //    minlength: "Your password must be at least 5 characters long"
            //},
            //terms: "Please accept our terms"
        },
        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.input-group').append(error);
            //if (element.is(":radio")) {
            //    error.appendTo(element.parents('.container'));
            //}
            //else { // This is the default behavior 
            //    error.insertAfter(element);
            //}
        },
        highlight: function (element, errorClass, validClass) {
            $(element).addClass('is-invalid');
        },
        unhighlight: function (element, errorClass, validClass) {
            $(element).removeClass('is-invalid');
        }
    });
}
$(document).ready(function () {
    $("#menuTopAdmin").addClass("nav-link dropdown-toggle show active");
    $("#divAdmin").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuAdminMember").addClass("dropdown-item active");
    bindData();
    $('body').on('click', '#btnCreateMember', function () {


        var div = getDivision();
        $("#selDivA").empty();
        $("#selDivA").append('<option value=' + "" + '>' + "--- Please select ---" + '</option>');
        $.each(div, function (div, value) {

            $("#selDivA").append('<option value=' + value.divCode + '>' + value.divName + '</option>');

        }); 


        $("#selDeptA").empty();
        $("#selDeptA").append('<option value=' + "" + '>' + "--- Please select ---" + '</option>');
        $("#selWcA").empty();
        $("#selWcA").append('<option value=' + "" + '>' + "--- Please select ---" + '</option>');
       



        validationAdd();
        $('#modalAddMember').modal('show');
    });

    $('body').on('change', '#selDiv', function () {
        var dep = getDepartment($("#selDiv").val());
        $("#selDept").empty();
        $.each(dep, function (dep, value) {

            $("#selDept").append('<option value=' + value.depCode + '>' + value.depName + '</option>');

        });
        //$("#selDept").val(response[0].dept);

        var wc = getWorkCenter($("#selDept").val());
        $("#selWc").empty();
        $.each(wc, function (wc, value) {

            $("#selWc").append('<option value=' + value.wcCode + '>' + value.wcName + '</option>');

        });

    });
    $('body').on('change', '#selDept', function () {
        var wc = getWorkCenter($("#selDept").val());
        $("#selWc").empty();
        $.each(wc, function (wc, value) {

            $("#selWc").append('<option value=' + value.wcCode + '>' + value.wcName + '</option>');

        });
    });

    $('body').on('change', '#selDivA', function () {
        var dep = getDepartment($("#selDivA").val());
        $("#selDeptA").empty();
        $.each(dep, function (dep, value) {

            $("#selDeptA").append('<option value=' + value.depCode + '>' + value.depName + '</option>');

        });

        var wc = getWorkCenter($("#selDeptA").val());
        $("#selWcA").empty();
        $.each(wc, function (wc, value) {

            $("#selWcA").append('<option value=' + value.wcCode + '>' + value.wcName + '</option>');

        });
    });
    $('body').on('change', '#selDeptA', function () {
        var wc = getWorkCenter($("#selDeptA").val());
        $("#selWcA").empty();
        $.each(wc, function (wc, value) {

            $("#selWcA").append('<option value=' + value.wcCode + '>' + value.wcName + '</option>');

        });


    });


    $('body').on('click', '#btnAdd', function () {


        if (!$("#modalAddMember").valid()) {
            return false;
        }
        if (!confirm("Are you sure ?")) {
            return false;
        }
        const data = {
            UserId: $("#txtEmpNoA").val(),
            Password: $("#txtEmpNoA").val(),
            Workcenter: $("#selWcA").val(),
            Gender: $("#selGebderA").val(),
            Firstname: $("#txtFirstNameA").val(),
            Lastname: $("#txtLastNameA").val(),
            Div: $("#selDivA").val(),
            Dept: $("#selDeptA").val(),
            Brand: $("#selBrandA").val(),
            Mail: $("#txtEmailA").val(),
            Picture:"",
        };
        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/Administrator/AddMember", // URL ของ API endpoint ที่ต้องการเรียกใช้
            data: JSON.stringify(data), // ส่งข้อมูลแบบ JSON
            contentType: "application/json; charset=utf-8", // ระบุ content type
            sync: true,
            beforeSend: function () {
                Swal.fire({
                    title: "Download data!",
                    html: "Please wait",
                    timerProgressBar: true,
                    didOpen: () => {
                        Swal.showLoading();
                    }
                });
            },
            success: function (response, status, xhr) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้

                Swal.close()
                if (xhr.status == "200") {
                    Swal.fire({
                        icon: "success",
                        title: "Your work has been saved",
                        confirmButtonText: "OK",
                    }).then((result) => {
                        /* Read more about isConfirmed, isDenied below */
                        if (result.isConfirmed) {
                            $('#modalAddMember').modal('toggle');
                            bindData();
                        }
                        else if (result.isDenied) {

                        }
                    });
                }
                else {
                    alert(xhr.status);
                }


            },
            error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                alert(error)

            }
        });
    });
    
    $('body').on('click', '#btnEdit', function () {
        if (!$("#modalEditMember").valid()) {
            return false;
        }
        if (!confirm("Are you sure ?")) {
            return false;
        }
        const data = {
            UserId: $("#txtEmpNo").val(),
            Password: $("#txtEmpNo").val(),
            Workcenter: $("#selWc").val(),
            Gender: $("#selGebder").val(),
            Firstname: $("#txtFirstName").val(),
            Lastname: $("#txtLastName").val(),
            Div: $("#selDiv").val(),
            Dept: $("#selDept").val(),
            Brand: $("#selBrand").val(),
            Mail: $("#txtEmail").val(),
            Picture: "",
        };


        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/Administrator/EditMember", // URL ของ API endpoint ที่ต้องการเรียกใช้
            data: JSON.stringify(data), // ส่งข้อมูลแบบ JSON
            contentType: "application/json; charset=utf-8", // ระบุ content type
            sync: true,
            beforeSend: function () {
                Swal.fire({
                    title: "Download data!",
                    html: "Please wait",
                    timerProgressBar: true,
                    didOpen: () => {
                        Swal.showLoading();
                    }
                });
            },
            success: function (response, status, xhr) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้
                 
                Swal.close()
                if (xhr.status == "200") {
                    Swal.fire({
                        icon: "success",
                        title: "Your work has been saved",
                        confirmButtonText: "OK",
                    }).then((result) => {
                        /* Read more about isConfirmed, isDenied below */
                        if (result.isConfirmed) {
                            $('#modalEditMember').modal('toggle');
                            bindData();
                        }
                        else if (result.isDenied) {

                        }
                    });
                }
                else {
                    alert(xhr.status);
                }

               
            },
            error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                alert(error)

            }
        });
    });
});