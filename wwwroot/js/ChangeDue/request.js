
function bindData(JobNumber) {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/ChangeDue/GetDataForChangeDue", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(JobNumber), // ส่งข้อมูลแบบ JSON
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
            var table1 = $('#tbJobRequest').DataTable({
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
               // responsive: true,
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
                            return row.model;
                        }
                    },
                    {
                        targets: 2,
                        // title: "IT Asset",
                        //width: "20%",
                        data: function (row, type, val, meta) {
                            return row.partName;
                        }
                    },
                    {
                        targets: 3,
                        // title: "Rent by",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.partNo;
                        }
                    },
                    {
                        targets: 4,
                        //title: "Tell",
                        width: "3%",
                        data: function (row, type, val, meta) {
                            return row.qty;
                        }
                    },
                    {
                        targets: 5,
                        // title: "Target return",
                        width: "5%",
                        data: function (row, type, val, meta) {
                            return row.unit;
                        }
                    },
                    {
                        targets: 6,
                        //title: "Status",
                        width: "5%",
                        data: function (row, type, val, meta) {
                            return row.unitPrice;
                        }
                    },
                    {
                        targets: 7,
                        // title: "Reason",
                        width: "10%",
                        data: function (row, type, val, meta) {
                            return row.amount;
                        }
                    },
                    {
                        targets: 8,
                        // title: "Reason",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.model3D;
                        }
                    },
                    {
                        targets: 9,
                        // title: "Reason",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.deliveryDate;
                        }
                    },
                    {
                        targets: 10,
                        width: "8%",
                        "data": function (row, type, val, meta) {
                            return "<button type='button' class='btn btn-primary btn-sm'  onclick='setDetail(" + '"' + row.jobNumber + '"' + ");'><i class='fa fa-caret-square-down'></i> Seemore</button>";
                        }
                    }

                ],
            });
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error.responseText)
            Swal.close()
        }
    });


}
function setDetail(jobID) {
    validation();


    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequestDetail", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(jobID), // ส่งข้อมูลแบบ JSON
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

            $("#lbJobNumber").text(response.jobNumber);
            $("#lbJobType").text(response.jobType);
            $("#lbJobClassify").text(response.classify);
            $("#lbJobWCRequest").text(response.wcrequest);
            $("#lbJobAccountCode").text(response.accountCode);
            $("#lbJobSubledger").text(response.subledger);
            $("#lbJobBudgetcode").text(response.budgetCode);
            $("#lbJobChageWC").text(response.chargeWc);
            $("#lbJobPlace").text(response.place);
            $("#lbJobContactPers").text(response.contactPers);
            $("#lbJobTel").text(response.tel);
            $("#lbJobPurpose").text(response.useFor);
            $("#lbJobProductCategory").text(response.productType);
            $("#lbJobProductDetail").text(response.productDetail);
            $("#lbJobProductRole").text(response.productFunction);
            $("#lbJobProductStepWork").text(response.productFunctionStep);
            //Table  
            $("#lbModel").text(response.model);
            $("#lbPartName").text(response.partName);
            $("#lbPartNo").text(response.partNo);
            $("#lbQty").text(response.qty);
            $("#lbUnit").text(response.unit);
            $("#lbUnitPrice").text(response.unitPrice);
            $("#lbAmount").text(response.amount);
            $("#lb3DModel").text(response.model3D);
            $("#lbDueDate").text(response.deliveryDate);



            //TDM input
            $("#txtTargetCost").val(response.amount);

            if (response.abilityAdjustment == "0") {
                $("#lbJustment").text("Yes");
            }
            else {
                $("#lbJustment").text("No");
            }

            if (response.dueOn == "0") {
                $("#lbDue").text("On due");
            }
            else {
                $("#lbDue").text("Over due");
            }

            $("#txtRemark1").val(response.abilityAdjustmentRemark);
            $("#txtDelDate").val(response.deliveryDate);
            $("#txtRemark2").val(response.deliveryDateRemark);







            $("#txtVariableCost").val(response.variableCost);
            $("#txtProcessCost").val(response.processCost);
            $("#txtTotalCost").val(response.totalCost);
            $("#txtVsTarget").val(response.vstarget);
            $("#txtRatio").val(response.ratio + " %");


            if (response.result == "0") {
                $("#lbResult").text("Over target");
            }
            else {
                $("#lbResult").text("On target");
            }
            $("#txtResonAccept").val(response.requesterAcceptReason);
            $("#txtPO").val(response.orderNo);
            getJ3Up();
            setApproval(jobID);
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });

    $('#modalDetailJob').modal('show');
}
function setApproval(jobID) {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetApprovalJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(jobID), // ส่งข้อมูลแบบ JSON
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

            $("#lbPrepare").html(response[0].firstName + "<br/>" + response[0].dateApprove);
            $("#lbCheck").html(response[1].firstName + "<br/>" + response[1].dateApprove);
            $("#lbApprove1").html(response[2].firstName + "<br/>" + response[2].dateApprove);
            $("#lbApprove2").html(response[3].firstName + "<br/>" + response[3].dateApprove);
            $("#lbP3Prepare").html(response[4].firstName + "<br/>" + response[4].dateApprove);
            $("#lbP3Check").html(response[5].firstName + "<br/>" + response[5].dateApprove);
            $("#lbP4Approve").html(response[6].firstName + "<br/>" + response[6].dateApprove);
            $("#lbP5J3Up").html(response[7].firstName + "<br/>" + response[7].dateApprove);
            $("#lbP5Mrg").html(response[8].firstName + "<br/>" + response[8].dateApprove);
            $("#lbP5GM").html(response[9].firstName + "<br/>" + response[9].dateApprove);
            $("#lbP5FM").html(response[10].firstName + "<br/>" + response[10].dateApprove);
            $("#lbP5VIP").html(response[11].firstName + "<br/>" + response[11].dateApprove);
            $("#lbP6PO").html(response[12].firstName + "<br/>" + response[12].dateApprove);
            new DataTable('#tbApproval', {

                //responsive: true,
                //orderable: false,
                dom: 't',
                pageLength: 50,
                responsive: true,
                "orderable": false,
                //  stateSave: true,
                destroy: true,
                data: response,
                columnDefs: [
                    {
                        targets: 0,
                        width: "5%",
                        data: function (row, type, val, meta) {
                            return meta.row + meta.settings._iDisplayStart + 1;
                        }
                    },
                    {
                        targets: 1,
                        width: "25%",
                        data: function (row, type, val, meta) {
                            return row.name;
                        }
                    },
                    {
                        targets: 2,
                        width: "10%",
                        data: function (row, type, val, meta) {
                            return row.wc;
                        }
                    },
                    {
                        targets: 3,

                        data: function (row, type, val, meta) {
                            return row.dateApprove;
                        }
                    },
                    {
                        targets: 4,
                        width: "30%",
                        data: function (row, type, val, meta) {
                            return row.status;
                        }
                    },
                    {
                        targets: 5,

                        data: function (row, type, val, meta) {
                            return row.remark;
                        }
                    },


                ],
            });


        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function getJ3Up() {
    var data = [];
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/ChangeDue/GetJ3Up", // URL ของ API endpoint ที่ต้องการเรียกใช้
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

            $("#selCheckBy").empty();
            $("#selCheckBy").append('<option value=' + "" + '>' + "--- Select Send to Check ---" + '</option>');
            $.each(response, function (response, value) {

                $("#selCheckBy").append('<option value=' + value.userId + '>' + "[" + value.brand + "] " + value.firstname + " " + value.lastname + '</option>');

            });
            Swal.close()
           
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
    return data;

}
function validation() {
    $('#modalDetailJob').validate({
        rules: {
            txtNewDelDate: {
                required: true,
                //email: true,
            },
            selCheckBy: {
                required: true,
                //email: true,
            },
             
        },
        messages: {
            txtNewDelDate: {
                required: "Please Input New Delivery Date",
            },
            selCheckBy: {
                required: "Please select send check by",
            },

        },
        errorElement: 'span',
        errorPlacement: function (error, element) {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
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
    $("#menuTopChangeDue").addClass("nav-link dropdown-toggle show active");
    $("#divChangeDue").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuPdeReuestChangeRequest").addClass("dropdown-item active");
    //bindData();
    $('#reservationdate').datetimepicker({
        format: 'DD-MM-YYYY'
    });
    $('body').on('click', '#btnChageDue', function () {


        if (!$("#modalDetailJob").valid()) {
            return false;
        }
        if (!confirm("Are you sure ?"))
        {
            return false;
        }

        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/ChangeDue/GetChangeDue", // URL ของ API endpoint ที่ต้องการเรียกใช้
            data: JSON.stringify($("#lbJobNumber").text()), // ส่งข้อมูลแบบ JSON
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
                Swal.close();
                if (xhr.status == "200") {
                    var _times = "1";
                    if (response != "null") {
                        _times = response[0].times;
                    }
                    

                    var data = {
                        JobNumber: $("#lbJobNumber").text(),
                        Times: _times,
                        CurrentStatusJob: "0",
                        DueOld: $("#txtDelDate").val(),
                        DueNew: $("#txtDelDateNew").val(),
                        CurrentStatusId: "1",
                        Reason: cookieObj.empno + "," + $("#selCheckBy").val(),
                    };

                    $.ajax({
                        type: "POST", // ส่ง request แบบ POST
                        url: "/ChangeDue/RequestChangeDue", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                            Swal.close();
                            if (xhr.status == "200") {
                                Swal.fire({
                                    icon: "success",
                                    title: "Your work has been saved",
                                    confirmButtonText: "OK",
                                }).then((result) => {
                                    /* Read more about isConfirmed, isDenied below */
                                    if (result.isConfirmed) {
                                        $('#modalDetailJob').modal('toggle');
                                        var table1 = $('#tbJobRequest').DataTable({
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
                                            // responsive: true,
                                            orderable: false,
                                            destroy: true,
                                            autoWidth: false,
                                            data: [],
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
                                                        return row.model;
                                                    }
                                                },
                                                {
                                                    targets: 2,
                                                    // title: "IT Asset",
                                                    //width: "20%",
                                                    data: function (row, type, val, meta) {
                                                        return row.partName;
                                                    }
                                                },
                                                {
                                                    targets: 3,
                                                    // title: "Rent by",
                                                    // width: "10%",
                                                    data: function (row, type, val, meta) {
                                                        return row.partNo;
                                                    }
                                                },
                                                {
                                                    targets: 4,
                                                    //title: "Tell",
                                                    width: "3%",
                                                    data: function (row, type, val, meta) {
                                                        return row.qty;
                                                    }
                                                },
                                                {
                                                    targets: 5,
                                                    // title: "Target return",
                                                    width: "5%",
                                                    data: function (row, type, val, meta) {
                                                        return row.unit;
                                                    }
                                                },
                                                {
                                                    targets: 6,
                                                    //title: "Status",
                                                    width: "5%",
                                                    data: function (row, type, val, meta) {
                                                        return row.unitPrice;
                                                    }
                                                },
                                                {
                                                    targets: 7,
                                                    // title: "Reason",
                                                    width: "10%",
                                                    data: function (row, type, val, meta) {
                                                        return row.amount;
                                                    }
                                                },
                                                {
                                                    targets: 8,
                                                    // title: "Reason",
                                                    // width: "10%",
                                                    data: function (row, type, val, meta) {
                                                        return row.model3D;
                                                    }
                                                },
                                                {
                                                    targets: 9,
                                                    // title: "Reason",
                                                    // width: "10%",
                                                    data: function (row, type, val, meta) {
                                                        return row.deliveryDate;
                                                    }
                                                },
                                                {
                                                    targets: 10,
                                                    width: "8%",
                                                    "data": function (row, type, val, meta) {
                                                        return "<button type='button' class='btn btn-primary btn-sm'  onclick='setDetail(" + '"' + row.jobNumber + '"' + ");'><i class='fa fa-caret-square-down'></i> Seemore</button>";
                                                    }
                                                }

                                            ],
                                        });
                                    }
                                    else if (result.isDenied) {

                                    }
                                });
                            }
                            else {
                                alert(xhr.status);
                            }
                        },
                        error: function (error, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                            alert(error.status)

                        }
                    });
                }
                else {
                    alert(xhr.status);
                }
            },
            error: function (error, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                alert(error.responseText)

            }
        });



       
    });
    
    $('body').on('click', '#btnSearch', function () {
        if ($("#txtSearch").val() == "") {
            $("#txtSearch").focus();
            alert(" Please input JobNumber !");
            return false;
        }
        bindData($("#txtSearch").val());
    });
});