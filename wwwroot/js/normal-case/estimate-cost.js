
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
            $("#lbJobMemo").text(response.memo);

            //Table  
            $("#lbModel").text(response.model);
            $("#lbPartName").text(response.partName);
            $("#lbPartNo").text(response.partNo);
            $("#lbQty").text(response.qty);
            $("#lbUnit").text(response.unit);
            $("#lbUnitPrice").text(formatCurrency(response.unitPrice));
         
            var _amount = parseFloat(response.amount)
            $("#lbAmount").text(formatCurrency(_amount.toFixed(2)));

            var priceOf = "Supplier";
            if (response.priceOf == "false") {
                priceOf = "Estimate";
            }
            var model3D = "Have";
            if (response.model3D == "false") {
                model3D = "Nat Have";
            }
            $("#lbPriceOf").text(priceOf);
            $("#lb3DModel").text(model3D);
            $("#lbDueDate").text(response.estDueDate);
            $("#lbJobPurpose").text(response.useFor);
            //TDM input
            $("#txtTargetCost").val(response.amount);
            $("#lbJobProductCategory").text(response.productType);
            $("#lbJobProductDetail").text(response.productDetail);
            $("#lbJobProductRole").text(response.productFunction);
            $("#lbJobProductStepWork").text(response.productFunctionStep);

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
            $("#txtRatio").val(response.ratio);


            if (response.result == "0") {
                $("#lbResult").text("Over target");
            }
            else {
                $("#lbResult").text("On target");
            }
            $("#txtResonAccept").val(response.requesterAcceptReason);
            $("#lbJobMemo").text(response.memo);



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
        sync: true,
        beforeSend: function () {
            //Swal.fire({
            //    title: "Download data!",
            //    html: "Please wait",
            //    timerProgressBar: true,
            //    didOpen: () => {
            //        Swal.showLoading();
            //    }

            //});
        },
        success: function (response) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้
            moment.locale('en');
            $("#lbPrepare").html(response[0].firstName + "<br/>" + response[0].dateApprove);
            $("#lbCheck").html(response[1].firstName + "<br/>" + response[1].dateApprove);
            $("#lbApprove1").html(response[2].firstName + "<br/>" + response[2].dateApprove);
            $("#lbApprove2").html(response[3].firstName + "<br/>" + response[3].dateApprove);
          
            var table = $('#tbApproval').DataTable({
                //responsive: true,
                //orderable: false,
                dom: 't',
                pageLength: 50,
                responsive: true,
                //"orderable": false,
                //  stateSave: true,
                destroy: true,
                data: response,
                columns: [
                    {
                       // targets: 0,
                        width: "5%",
                        data: function (row, type, val, meta) {
                            return meta.row + meta.settings._iDisplayStart + 1;
                        }
                    },
                    {
                        //targets: 1,
                        width: "25%",
                        data: function (row, type, val, meta) {
                            return  row.name;
                        }
                    },
                    {
                        //targets: 2,
                        width: "10%",
                        data: function (row, type, val, meta) {
                            return row.wc;
                        }
                    },
                    {
                        //targets: 3,

                        data: function (row, type, val, meta) {
                            return row.dateApprove;
                        }
                    },
                    {
                        //targets: 4,
                        width: "30%",
                        data: function (row, type, val, meta) {
                            return row.status;
                        }
                    },
                    {
                        //targets: 5,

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
        url: "/NormalCase/GetDataJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("4,101"), // ส่งข้อมูลแบบ JSON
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
                responsive: true,
                orderable: false,
                destroy: true,
               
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
                            return formatCurrency(row.unitPrice);
                        }
                    },
                    {
                        targets: 7,
                        // title: "Reason",
                        width: "10%",
                        data: function (row, type, val, meta) {

                           // var _amount = parseFloat(row.amount)
                           // return _amount.toFixed(2);

                            return formatCurrency(row.amount);

                            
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
                            return row.estDueDate;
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
function validation() {
    $('#modalDetailJob').validate({
        rules: {
            txtRemark1: {
                required: true,
                //email: true,
            },
            txtDelDate: {
                required: true,
                //email: true,
            },
            txtRemark2: {
                required: true
            },
            due: {
                required: true
            },
            justment: {
                required: true
            },
            txtTargetCost: {
                required: true
            },
            txtVariableCost: {
                required: true
            },
            txtProcessCost: {
                required:true,
            },
            selResult: {
                required: true,
                
            },
            //terms: {
            //    required: true
            //},
        },
        messages: {
            txtRemark1: {
                required: "Please enter Ramark",
            },
            txtDelDate: {
                required: "Please enter Delivery Date",
            },
            txtRemark2: {
                required: "Please enter Ramark",
            },
            due: {
                required: "Please select Due",
            },
            justment: {
                required: "Please select Judement",
            },
            txtTargetCost: {
                required: "Please enter Target Cost",
            },
            txtVariableCost: {
                required: "Please enter Variable Cost",
            },
            txtProcessCost: {
                required: "Please enter Variable Cost",
            },
            selResult: {
                required: "Please select result",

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
function calculate() {
    var result = parseFloat($("#txtVariableCost").val()) + parseFloat($("#txtProcessCost").val());
    $("#txtTotalCost").val(result.toFixed(2));

    var result2 = parseFloat($("#txtTargetCost").val()) - parseFloat($("#txtTotalCost").val());
    $("#txtVsTarget").val(result2.toFixed(2));

    var result3 = (parseFloat($("#txtTotalCost").val()) / parseFloat($("#txtTargetCost").val())) * 100;
    $("#txtRatio").val(result3.toFixed(2));


    if (parseFloat($("#txtTotalCost").val()) > parseFloat($("#txtTargetCost").val())) {
        $("#selResult").val("0");
    }
    else {
        $("#selResult").val("1");
    }
}

$(document).ready(function () {
    $("#menuTopNormalCase").addClass("nav-link dropdown-toggle show active");
    $("#divNormal").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuEstimateCost").addClass("dropdown-item active");

    //Swal.fire({
    //    title: "The Internet?",
    //    text: "That thing is still around?",
    //    icon: "question"
    //});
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
    
    $('#reservationdate').datetimepicker({
        format: 'DD-MM-YYYY'
    });

    $('body').on('click', '#btnPrepare', function () {
      
        if (!$("#modalDetailJob").valid()) {
            return false;
        }
        if (!confirm("Are you sure !")) {
            return false;
        }
        const data = {
            JobNumber: $("#lbJobNumber").text(),
            OrderId: "",
            AbilityAdjustment: $("input[name='justment']:checked").val(),
            AbilityAdjustmentRemark: $("#txtRemark1").val(),
            DeliveryDate: $("#txtDelDate").val(),
            DueOn: $("input[name='due']:checked").val(),
            DeliveryDateRemark: $("#txtRemark2").val(),
            TargetCost: $("#txtTargetCost").val(),
            VariableCost: $("#txtVariableCost").val(),
            ProcessCost: $("#txtProcessCost").val(),
            TotalCost: $("#txtTotalCost").val(),
            Vstarget: $("#txtVsTarget").val(),
            Ratio: $("#txtRatio").val(),
            Result: $("#selResult").val(),
            Psrecheck: cookieObj.empno,
            CurrentStatusId : "5"
        };

        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/NormalCase/TDMPrepare", // URL ของ API endpoint ที่ต้องการเรียกใช้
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

    $('body').on('click', '#btnSendBack', function () {

        if (!$("#modalDetailJob").valid()) {
            return false;
        }
        if (!confirm("Are you sure !")) {
            return false;
        }
        const data = {
            JobNumber: $("#lbJobNumber").text(),
            OrderId: "",
            AbilityAdjustment: $("input[name='justment']:checked").val(),
            AbilityAdjustmentRemark: $("#txtRemark1").val(),
            DeliveryDate: $("#txtDelDate").val(),
            DueOn: $("input[name='due']:checked").val(),
            DeliveryDateRemark: $("#txtRemark2").val(),
            TargetCost: $("#txtTargetCost").val(),
            VariableCost: $("#txtVariableCost").val(),
            ProcessCost: $("#txtProcessCost").val(),
            TotalCost: $("#txtTotalCost").val(),
            Vstarget: $("#txtVsTarget").val(),
            Ratio: $("#txtRatio").val(),
            Result: $("#selResult").val(),
            Psrecheck: cookieObj.empno,
            CurrentStatusId: "102"
        };

        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/NormalCase/TDMSendBack", // URL ของ API endpoint ที่ต้องการเรียกใช้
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