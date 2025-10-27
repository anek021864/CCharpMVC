
function setDetail(jobID) {
    //validation();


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
            $("#hiddenOrderId").val(response.orderId);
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
            $("#lbUnitPrice").text(formatCurrency(response.unitPrice));
            $("#lbAmount").text(formatCurrency(response.amount));
            $("#lb3DModel").text(response.model3D);
            $("#lbDueDate").text(response.deliveryDate);
            $("#hiddentUrgent").val(response.urgent);
            if (response.urgent == "Y") {

                $("#divUrgent").css("display", "block");
                $("#divApproveUrgent").css("display", "block");
                $("#divApproveNormal").css("display", "none");
                // $("#txtUrgentReason").text(response.urgentRemark);
                $("#txtResonAcceptUrgent").text(response.urgentRemark);
            }
            else {
                $("#divApproveUrgent").css("display", "none");
                $("#divApproveNormal").css("display", "block");
                $("#divUrgent").css("display", "none");
                $("#txtResonAcceptUrgent").text("");
            }

            //TDM input
            $("#txtTargetCost").val(formatCurrency(response.amount));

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
            $("#lbJobMemo").text(response.memo);







            $("#txtVariableCost").val(formatCurrency(response.variableCost));
            $("#txtProcessCost").val(formatCurrency(response.processCost));
            $("#txtTotalCost").val(formatCurrency(response.totalCost));
            $("#txtVsTarget").val(formatCurrency(response.vstarget));
            $("#txtRatio").val(response.ratio + " %");


            if (response.result == "0") {
                $("#lbResult").text("Over target");
            }
            else {
                $("#lbResult").text("On target");
            }
            $("#txtResonAccept").val(response.requesterAcceptReason);


            $("#txtPhoneForm").val(response.phoneFrom);
            $("#txtPhoneTo").val(response.phoneTo);
            $("#txtPhoneDate").val(response.phoneDate);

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

            if ($("#hiddentUrgent").val() == "N") {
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

                $("#lbGMPdeApproveUrgent").html("-" + "<br/>" + "-");
                $("#lbFMApproveUrgent").html("-" + "<br/>" + "-");
                $("#lbVIPApproveUrgent").html("-" + "<br/>" + "-");
                $("#lbGMTdmApproveUrgent").html("-" + "<br/>" + "-");
                $("#lbMgrTdmApproveUrgent").html("-" + "<br/>" + "-");
                $("#lbJ3UpTdmApproveUrgent").html("-" + "<br/>" + "-");

            }
            else {
                $("#lbPrepare").html(response[0].firstName + "<br/>" + response[0].dateApprove);
                $("#lbCheck").html(response[1].firstName + "<br/>" + response[1].dateApprove);
                $("#lbApprove1").html(response[2].firstName + "<br/>" + response[2].dateApprove);
                $("#lbApprove2").html(response[3].firstName + "<br/>" + response[3].dateApprove);

                $("#lbGMPdeApproveUrgent").html(response[4].firstName + "<br/>" + response[4].dateApprove);
                $("#lbFMApproveUrgent").html(response[5].firstName + "<br/>" + response[5].dateApprove);
                $("#lbVIPApproveUrgent").html(response[6].firstName + "<br/>" + response[6].dateApprove);
                $("#lbGMTdmApproveUrgent").html(response[7].firstName + "<br/>" + response[7].dateApprove);
                $("#lbMgrTdmApproveUrgent").html(response[8].firstName + "<br/>" + response[8].dateApprove);
                $("#lbJ3UpTdmApproveUrgent").html(response[9].firstName + "<br/>" + response[9].dateApprove);




                $("#lbP3Prepare").html("-" + "<br/>" + "-");
                $("#lbP3Check").html("-" + "<br/>" + "-");
                $("#lbP4Approve").html("-" + "<br/>" + "-");
                $("#lbP5J3Up").html("-" + "<br/>" + "-");
                $("#lbP5Mrg").html("-" + "<br/>" + "-");
                $("#lbP5GM").html("-" + "<br/>" + "-");
                $("#lbP5FM").html("-" + "<br/>" + "-");
                $("#lbP5VIP").html("-" + "<br/>" + "-");
                $("#lbP6PO").html("-" + "<br/>" + "-");

            }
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
function bindData() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequestByGM", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("6,1006,1006.1"), // ส่งข้อมูลแบบ JSON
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

                            var _amount = parseFloat(row.amount)
                            return _amount.toFixed(2);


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

            alert(error)

        }
    });
}
$(document).ready(function () {
    $("#menuTopNormalCase").addClass("nav-link dropdown-toggle show active");
    $("#divNormal").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuGMApprove").addClass("dropdown-item active");
    bindData();

    new DataTable('#example', {
        responsive: true
    });
    new DataTable('#tbPartList', {
        dom: 't',
        responsive: true
    });
    new DataTable('#tbJudement', {
        dom: 't',
        responsive: true
    });
    new DataTable('#tbCostEvalution', {
        dom: 't',
        responsive: true
    });
    //new DataTable('#tbApproval', {
    //    dom: 't',
    //    responsive: true
    //});
    $('#reservationdate').datetimepicker({
        format: 'DD-MM-YYYY'
    });



    $('body').on('click', '#btnGMApprove', function () {
        if (cookieObj.band != "GM" && cookieObj.band != "ADMIN") {
            Swal.fire({
                icon: "error",
                title: "Authorized",
                text: "You are not authorized.!",

            });
            return false;
        }

        if (!confirm("Are you sure !")) {
            return false;
        }
        const data = {
            JobNumber: $("#lbJobNumber").text(),
            //OrderId: "",
            //AbilityAdjustment: $("input[name='justment']:checked").val(),
            //AbilityAdjustmentRemark: $("#txtRemark1").val(),
            //DeliveryDate: $("#txtDelDate").val(),
            //DueOn: $("input[name='due']:checked").val(),
            //DeliveryDateRemark: $("#txtRemark2").val(),
            //TargetCost: $("#txtTargetCost").val(),
            //VariableCost: $("#txtVariableCost").val(),
            //ProcessCost: $("#txtProcessCost").val(),
            //TotalCost: $("#txtTotalCost").val(),
            //Vstarget: $("#txtVsTarget").val(),
            //Ratio: $("#txtRatio").val(),
            //Result: $("#selResult").val(),
            Psrecheck: cookieObj.empno,
            CurrentStatusId: "7"
        };

        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/NormalCase/TDMApprove", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
            error: function (response, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                alert(xhr.status)

            }
        });



    });

    $('body').on('click', '#btnConfirm', function () {

        if (cookieObj.band != "GM" && cookieObj.band != "ADMIN") {
            Swal.fire({
                icon: "error",
                title: "Authorized",
                text: "You are not authorized.!",

            });
            return false;
        }

        const swalWithBootstrapButtons = Swal.mixin({
            customClass: {
                confirmButton: "btn btn-success",
                cancelButton: "btn btn-danger"
            },
        });
        swalWithBootstrapButtons.fire({
            title: "Are you sure?",
            text: "You won't be able to revert this!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Yes, Approve Job Request!",
            cancelButtonText: "No, Return Job Request!",
            reverseButtons: false
        }).then((result) => {
            if (result.isConfirmed) {


                const data = {
                    JobNumber: $("#lbJobNumber").text(),
                    //OrderId: "",
                    //AbilityAdjustment: $("input[name='justment']:checked").val(),
                    //AbilityAdjustmentRemark: $("#txtRemark1").val(),
                    //DeliveryDate: $("#txtDelDate").val(),
                    //DueOn: $("input[name='due']:checked").val(),
                    //DeliveryDateRemark: $("#txtRemark2").val(),
                    //TargetCost: $("#txtTargetCost").val(),
                    //VariableCost: $("#txtVariableCost").val(),
                    //ProcessCost: $("#txtProcessCost").val(),
                    //TotalCost: $("#txtTotalCost").val(),
                    //Vstarget: $("#txtVsTarget").val(),
                    //Ratio: $("#txtRatio").val(),
                    //Result: $("#selResult").val(),
                    Psrecheck: cookieObj.empno,
                    CurrentStatusId: "7"
                };

                $.ajax({
                    type: "POST", // ส่ง request แบบ POST
                    url: "/NormalCase/TDMApprove", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                    error: function (response, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                        alert(xhr)

                    }
                });
            } else if (result.dismiss === Swal.DismissReason.cancel) {
                Swal.fire({
                    title: "Submit your Comment",
                    input: "text",
                    inputAttributes: {
                        autocapitalize: "off"
                    },
                    showCancelButton: true,
                    confirmButtonText: "Return",
                    showLoaderOnConfirm: true,

                }).then((result) => {
                    if (result.isConfirmed) {

                        const data = {
                            JobNumber: $("#lbJobNumber").text(),
                            //OrderId: "",
                            //AbilityAdjustment: $("input[name='justment']:checked").val(),
                            //AbilityAdjustmentRemark: $("#txtRemark1").val(),
                            //DeliveryDate: $("#txtDelDate").val(),
                            //DueOn: $("input[name='due']:checked").val(),
                            //DeliveryDateRemark: $("#txtRemark2").val(),
                            //TargetCost: $("#txtTargetCost").val(),
                            //VariableCost: $("#txtVariableCost").val(),
                            //ProcessCost: $("#txtProcessCost").val(),
                            //TotalCost: $("#txtTotalCost").val(),
                            //Vstarget: $("#txtVsTarget").val(),
                            //Ratio: $("#txtRatio").val(),
                            RemarkReturn: result.value,
                            Psrecheck: cookieObj.empno,
                            CurrentStatusId: "101"
                        };

                        $.ajax({
                            type: "POST", // ส่ง request แบบ POST
                            url: "/NormalCase/TDMReturn", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                            error: function (response, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                                alert(xhr)

                            }
                        });
                    }
                });
            }
        });


    });
    $('body').on('click', '#btnConfirmUrgent', function () {

        if (cookieObj.band != "GM" && cookieObj.band != "ADMIN") {
            Swal.fire({
                icon: "error",
                title: "Authorized",
                text: "You are not authorized.!",

            });
            return false;
        }

        const swalWithBootstrapButtons = Swal.mixin({
            customClass: {
                confirmButton: "btn btn-success",
                cancelButton: "btn btn-danger"
            },
        });
        swalWithBootstrapButtons.fire({
            title: "Are you sure?",
            text: "You won't be able to revert this!",
            icon: "warning",
            showCancelButton: false,
            confirmButtonText: "Yes, Approve Job Request!",
            cancelButtonText: "No, Cancel Job Request!",
            reverseButtons: false
        }).then((result) => {
            if (result.isConfirmed) {

                if (!confirm("Are you sure !")) {
                    return false;
                }
                const data = {
                    JobNumber: $("#lbJobNumber").text(),
                    //OrderId: "",
                    //AbilityAdjustment: $("input[name='justment']:checked").val(),
                    //AbilityAdjustmentRemark: $("#txtRemark1").val(),
                    //DeliveryDate: $("#txtDelDate").val(),
                    //DueOn: $("input[name='due']:checked").val(),
                    //DeliveryDateRemark: $("#txtRemark2").val(),
                    //TargetCost: $("#txtTargetCost").val(),
                    //VariableCost: $("#txtVariableCost").val(),
                    //ProcessCost: $("#txtProcessCost").val(),
                    //TotalCost: $("#txtTotalCost").val(),
                    //Vstarget: $("#txtVsTarget").val(),
                    //Ratio: $("#txtRatio").val(),
                    //Result: $("#selResult").val(),
                    Psrecheck: cookieObj.empno,
                    CurrentStatusId: "1007"
                };

                $.ajax({
                    type: "POST", // ส่ง request แบบ POST
                    url: "/NormalCase/TDMApproveUrgent", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                    error: function (response, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                        alert(xhr)

                    }
                });
            } else if (result.dismiss === Swal.DismissReason.cancel) {
                Swal.fire({
                    title: "Submit your Comment",
                    input: "text",
                    inputAttributes: {
                        autocapitalize: "off"
                    },
                    showCancelButton: true,
                    confirmButtonText: "Cancel Job",
                    confirmButtonColor: '#d33',
                    cancelButtonText: "Close",
                    showLoaderOnConfirm: true,

                }).then((result) => {
                    if (result.isConfirmed) {

                        const data = {
                            JobNumber: $("#lbJobNumber").text(),
                            //OrderId: "",
                            //AbilityAdjustment: $("input[name='justment']:checked").val(),
                            //AbilityAdjustmentRemark: $("#txtRemark1").val(),
                            //DeliveryDate: $("#txtDelDate").val(),
                            //DueOn: $("input[name='due']:checked").val(),
                            //DeliveryDateRemark: $("#txtRemark2").val(),
                            //TargetCost: $("#txtTargetCost").val(),
                            //VariableCost: $("#txtVariableCost").val(),
                            //ProcessCost: $("#txtProcessCost").val(),
                            //TotalCost: $("#txtTotalCost").val(),
                            //Vstarget: $("#txtVsTarget").val(),
                            //Ratio: $("#txtRatio").val(),
                            RemarkReturn: result.value,
                            Psrecheck: cookieObj.empno,
                            CurrentStatusId: "1200"
                        };

                        $.ajax({
                            type: "POST", // ส่ง request แบบ POST
                            url: "/NormalCase/ManagementSendBack", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                            error: function (response, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                                alert(xhr)

                            }
                        });
                    }
                });
            }
        });


    });
    $('body').on('click', '#btnDownloadDrawing', function () {


        if ($("#lbJobClassify").text() == "INHOUSE_MODIFY" || $("#lbJobClassify").text() == "INHOUSE_REPAIR") {
            downloadDrawing($("#hiddenOrderId").val());
        }
        else {
            DownloadDrawingNR($("#lbPartNo").text(), $("#lbJobWCRequest").text());
        }


    });
    $('body').on('click', '#btnDownloadInspection', function () {

        if ($("#lbJobClassify").text() == "INHOUSE_MODIFY" || $("#lbJobClassify").text() == "INHOUSE_REPAIR") {
            downloadInspection($("#hiddenOrderId").val());
        }
        else {
            DownloadInspectionNR($("#lbPartNo").text(), $("#lbJobWCRequest").text());
        }

    });
    $('body').on('click', '#btnDownloadEstimate', function () {
        if ($("#lbJobClassify").text() == "INHOUSE_MODIFY" || $("#lbJobClassify").text() == "INHOUSE_REPAIR") {
            downloadEstimateCost($("#hiddenOrderId").val());
        }
        else {
            DownloadEstimateCostNR($("#lbPartNo").text(), $("#lbJobWCRequest").text());
        }

    });
    $('body').on('click', '#btnDownloadMoreAttach', function () {
        downloadMoreAttach($("#hiddenOrderId").val());
    });
});