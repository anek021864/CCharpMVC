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
            $("#hiddentUrgent").val(response.urgent);
            if (response.urgent == "Y") {
               
                $("#divUrgent").css("display", "block");
                $("#divUrgent").css("display", "none");
               // $("#txtUrgentReason").text(response.urgentRemark);
                $("#txtResonAcceptUrgent").text(response.urgentRemark);
            }
            else {
                $("#divUrgent").css("display", "none");
                $("#txtResonAcceptUrgent").text("");
            }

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
           // var _amount = parseFloat(response.amount)
            $("#lbAmount").text(formatCurrency(response.amount));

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
            $("#lbDueDate").text(response.deliveryDate);
            $("#lbJobMemo").text(response.memo);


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







            $("#txtVariableCost").val(formatCurrency(response.variableCost));
            $("#txtProcessCost").val(formatCurrency(response.processCost));
            $("#txtTotalCost").val(formatCurrency(response.totalCost));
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

            $("#txtPhoneForm").val(response.phoneFrom);
            $("#txtPhoneTo").val(response.phoneTo);
            $("#txtPhoneDate").val(response.phoneDate);
            setApproval(jobID);

            setDetailSlip(jobID);
            //setDetailIntraCompany(jobID);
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
            $("#txtResonAccept").val(response[7].remark);
            new DataTable('#tbApproval', {

                //responsive: true,
                //orderable: false,
                dom: 't',
                pageLength: 50,
                autoWidth: false,
                destroy: true,
                data: response,
                columnDefs: [
                    {
                        targets: 0,
                        width: "3%",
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
        url: "/OverAll/GetDataJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("10.1,1011"), // ส่งข้อมูลแบบ JSON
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
                pageLength:20,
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
                            return row.jobNumber;
                        }
                    },
                    {
                        targets: 2,
                        // title: "IT Asset",
                        width: "8%",
                        data: function (row, type, val, meta) {
                            if (row.urgent == "Y") {
                                return "Urgent";
                            }
                            else {
                                return "Normal";
                            }
                           
                        }
                    },
                    {
                        targets: 3,
                        // title: "IT Asset",
                        width: "8%",
                        data: function (row, type, val, meta) {
                            return row.model;
                        }
                    },
                    {
                        targets: 4,
                        // title: "IT Asset",
                        //width: "20%",
                        data: function (row, type, val, meta) {
                            return row.partName;
                        }
                    },
                    {
                        targets: 5,
                        // title: "Rent by",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.partNo;
                        }
                    },
                    {
                        targets: 6,
                        //title: "Tell",
                        width: "3%",
                        data: function (row, type, val, meta) {
                            return row.qty;
                        }
                    },
                    {
                        targets: 7,
                        data: function (row, type, val, meta) {
                            return row.status;
                        }
                    },

                    {
                        targets: 8,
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
            txtPO: {
                required: true,
                //email: true,
            },
            //txtPOIssueDate: {
            //    required: true,
            //    //email: true,
            //}
        },
        messages: {
            txtPO: {
                required: "Please enter PO Number",
            },
            //txtPOIssueDate: {
            //    required: "Please enter PO Date",
            //},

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

function setDetailSlip(IssueNo) {
    //validation();
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlipDetail", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(IssueNo), // ส่งข้อมูลแบบ JSON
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

            if (response != undefined) {
                $("#lbJobNumberSl").text(response.jobNumber);
                $("#lbOrderNoSl").text(response.orderNumber);
                $("#lbPartNameSl").text(response.partName);
                $("#lbPartNoSl").text(response.partNo);
                $("#lbQtySl").text(response.qty);
                $("#lbUnitSl").text(response.unit);
                $("#lbUnitPriceSl").text(response.unitPrice);
                $("#lbAttentionDiv").text(response.wcRequest);
                

                $("#lbContact").text(response.contactPers);
                $("#lbIssueDate").text(response.issueDate);
                //$("#lbResult").text(response.inspectionResult);
                $("#lbRemark").text(response.remark);
                $("#txtDeliverySlipNumber").val(response.issueNo);
                

                $("#lbQty").text(response.qty);
                var designCost = parseFloat(response.designCost);
                $("#lbDesignCostSl").text(formatCurrency(designCost));
                $("#lbChageWC").text(response.chargeWC);
                $("#lbAccountCode").text(response.accountCode);
                $("#lbBGCode").text(response.budgetCode);
                $("#lbSubledger").text(response.subledger);             

                var totalAmountTdm = parseFloat(response.unitPrice) + parseFloat(designCost);
                $("#lbAmountSl").text(formatCurrency(response.amount));
                $("#lbTotalAmountSl").text(formatCurrency(response.totalAmount));
                $("#lbTotalAmountTdm").text(formatCurrency(response.totalAmount));
                $("#lbTotalAmountPde").text(formatCurrency(response.amountPde));
                $("#lbEstPriceTdmSl").text(formatCurrency(response.totalCost));


                $("#lbTotalAmount").text(formatCurrency(totalAmountTdm));
               
                $("#lbTotalAmountPde").text(formatCurrency(response.estUnitPrice));
                $("#lbEstPriceTdm").text(formatCurrency(response.totalCost));




                var actualPriceTdm = parseFloat(response.unitPrice)
                $("#lbActualPriceTdmSl").text(formatCurrency(actualPriceTdm));
                $("#lbTotalAmountTdm").text(formatCurrency(actualPriceTdm));
                $("#txtDifReason").val(response.reasonCostDif);

                $("#lbRemarkDesignCost").text("Design cost " + formatCurrency(designCost) + " THB");
                $("#txtWCIntra").val(response.dPayWc);
                $("#txtAccountCodeIntra").val(response.dAccountCode);
                $("#txtBGCodeIntra").val(response.dBudgetCode);
                $("#txtSubledgerIntra").val(response.dSubledger);
                setApprovalSlip(response.issueNo);
                setReceiveHistory();
            }
            else {
                $("#lbJobNumberSl").text("-");
                $("#lbOrderNoSl").text("-");
                $("#lbPartNameSl").text("-");
                $("#lbPartNoSl").text("-");
                $("#lbQtySl").text("-");
                $("#lbUnitSl").text("-");
                $("#lbUnitPriceSl").text("-");
                $("#lbAmountSl").text("-");
                $("#lbContact").text("-");
                $("#lbIssueDate").text("-");
                $("#lbResultSl").text("-");
                $("#lbRemark").text("-");
                $("#txtDeliverySlipNumber").val("-");
                $("#lbAttentionDiv").text("-");

                $("#lbSending").html("-");
                $("#lbTdmIssue").html("-" + "<br/>" + "-");
                $("#lbTdmCheck").html("-" + "<br/>" + "-");
                $("#lbPdeReceive").html("-" + "<br/>" + "-");
                $("#lbPdeAccept").html("-" + "<br/>" + "-");
                $("#lbTdmClose1").html("-" + "<br/>" + "-");
                $("#lbTdmClose2").html("-" + "<br/>" + "-");
                setReceiveHistory();
            }


            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });



    $('#modalDeliverySlip').modal('show');
}
function setApprovalSlip(jobID) {
    $("#lbSending").html("-");
    $("#lbTdmIssue").html("-" + "<br/>" + "-");
    $("#lbTdmCheck").html("-" + "<br/>" + "-");
    $("#lbPdeReceive").html("-" + "<br/>" + "-");
    $("#lbPdeAccept").html("-" + "<br/>" + "-");
    $("#lbTdmClose1").html("-" + "<br/>" + "-");
    $("#lbTdmClose2").html("-" + "<br/>" + "-");
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetApprovalDeliverySlip", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(jobID), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        async: false,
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

            if (response != undefined) {

                $("#lbSending").html(response[0].firstName);
                $("#lbTdmIssue").html(response[0].firstName + "<br/>" + response[0].dateApprove);
                $("#lbTdmCheck").html(response[1].firstName + "<br/>" + response[1].dateApprove);
                $("#lbTdmMgrCostDifApprove").html(response[2].firstName + "<br/>" + response[2].dateApprove);
                $("#lbTdmGmCostDifApprove").html(response[3].firstName + "<br/>" + response[3].dateApprove);

                $("#lbPdeGmCostDifApprove").html(response[4].firstName + "<br/>" + response[4].dateApprove);
                $("#lbFMCostDifApprove").html(response[5].firstName + "<br/>" + response[5].dateApprove);
                $("#lbPresidentCostDifApprove").html(response[6].firstName + "<br/>" + response[6].dateApprove);

                $("#lbPdeReceive").html(response[8].firstName + "<br/>" + response[8].dateApprove);
                $("#lbPdeAccept").html(response[9].firstName + "<br/>" + response[9].dateApprove);
                $("#lbJ4PdeApprove").html(response[10].firstName + "<br/>" + response[10].dateApprove);
                $("#lbPdeApprove").html(response[11].firstName + "<br/>" + response[11].dateApprove);
                $("#lbTdmClose1").html(response[12].firstName + "<br/>" + response[12].dateApprove);
                $("#lbTdmClose2").html(response[13].firstName + "<br/>" + response[13].dateApprove);
                new DataTable('#tbApprovalDeliverySlip', {

                    //responsive: true,
                    //orderable: false,
                    dom: 't',
                    pageLength: 50,
                    //responsive: true,
                    /* "orderable": false,*/
                    //  stateSave: true,
                    destroy: true,
                    data: response,
                    autoWidth: false,
                    columnDefs: [
                        {
                            targets: 0,
                            width: "3%",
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
            }
            else {
                $("#lbSending").html("-");
                $("#lbTdmIssue").html("-" + "<br/>" + "-");
                $("#lbTdmCheck").html("-" + "<br/>" + "-");
                $("#lbPdeReceive").html("-" + "<br/>" + "-");
                $("#lbPdeAccept").html("-" + "<br/>" + "-");
                $("#lbTdmClose1").html("-" + "<br/>" + "-");
                $("#lbTdmClose2").html("-" + "<br/>" + "-");
            }

            //  Swal.close()

        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function setReceiveHistory() {




    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataInspectionNg", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify($("#txtDeliverySlipNumber").val()), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        sync: true,
        beforeSend: function () {
            //$('body ').loading({
            //    theme: 'dark',
            //    message: 'Please wait...',
            //    start: true
            //});
        },
        success: function (response, status, xhr) { // ถ้า request สำเร็จ ให้ทำงานในฟังก์ชันนี้


            var table = $('#tbReceiveHistory').DataTable({
                responsive: true,
                destroy: true,
                dom: 't',
                pageLength: -1,
                "orderable": false,
                autoWidth: false,
                data: response,
                //columnDefs: [
                //    {
                //        orderable: false,
                //        className: 'select-checkbox',
                //        targets: 0
                //    }

                //],
                //select: {
                //    'style': 'multi',
                //    selector: 'td:first-child',
                //    type: "checkbox"
                //}, 

                columns: [

                    {
                        targets: 0,
                        data: function (row, type, val, meta) {
                            return meta.row + meta.settings._iDisplayStart + 1;
                        }
                    },
                    {
                        targets: 1,
                        title: "IssueNo",
                        width: "5%",
                        data: "issueNo"
                    },
                    {
                        targets: 2,
                        title: "Receive By",
                        data: "receiveBy"
                    },
                    {
                        targets: 3,
                        title: "Date",
                        data: "receiveDate"
                    },
                    {
                        targets: 4,
                        title: "Inspection By",
                        data: "inspectionBy"
                    },
                    {
                        targets: 5,
                        title: "Date",
                        data: "inspectionDate"
                    },
                    {
                        targets: 6,
                        title: "Result",
                        data: "inspectionResult"
                    },
                    {
                        targets: 7,
                        title: "Reject (Q'ty)",
                        data: "reject"
                    },

                ],

            });






            $(':loading').loading('stop');

        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้
            if (error.status == "405") {
                alert(error.responseText); // แสดง error message ใน console''
            }
            if (error.status == "404") {
                alert(error.statusText); // แสดง error message ใน console''
            }
            if (error.status == "401") {
                alert(error.statusText);
                alert("Time out. Please logout and login again.");
            }
            checkApi = false;
            $(':loading').loading('stop');
        }
    });
}
function setDetailIntraCompany(JobNumber) {
    var dataTemp = {
        AccountCode: "",
        BudgetCode: "",
        ChargWC: "",
        ControlNumber: "-",
        CurrentStatusId: "0",
        IssueNo: "-",
        JobNumber: JobNumber,
        Subledger: "",
        UserId: "",

    };

    $.ajax({
        url: "/IntraCompany/GetDetailIntraCompany", // URL ของ API endpoint ที่ต้องการเรียกใช้
        type: 'POST',
        headers: {

            'Content-Type': 'application/json; charset=utf-8 ',
        },
        //dataType: "json",
        sync: true,
        data: JSON.stringify(dataTemp),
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


            if (response != undefined) {
                $("#lbControlNoIntra").text(response.controlNumber);
                $("#lbDateIntra").text(response.issueDate);
                $("#lbJobNumberIntra").text(response.jobNumber);
                $("#lbPartNoIntra").text(response.partNo);
                $("#lnPartNameIntra").text(response.partName);
                $("#lbJobTypeIntra").text(response.jobType);
                $("#lbJobClassifyIntra").text(response.classify);

                $("#lbQtyIntra").text(response.qty);
                $("#lbDesignCostIntra").text(response.designCost);
                $("#lbPriceIntra").text(response.unitPrice);
                $("#lbChageWCIntra").text(response.chargeWC);
                $("#lbAccountCodeIntra").text(response.accountCode);
                $("#lbBGCodeIntra").text(response.budgetCode);
                $("#lbSubledgerIntra").text(response.subledger);
                $("#lbPriceTdmIntra").text(response.unitPriceTdm);


                $("#txtWCIntra").val(response.chargWCIntra);
                $("#txtAccountCodeIntra").val(response.accountCodeIntra);
                $("#txtBGCodeIntra").val(response.budgetCodeIntra);
                $("#txtSubledgerIntra").val(response.subledgerIntra);

                var priceOld = response.unitPrice;
                var priceNew = response.unitPriceTdm;


                if (priceNew >= 20000 && priceOld < 20000) {
                    $("#radExToEq").prop("checked", true);
                    $("#radEqToEx").prop("checked", false);
                }
                else {
                    $("#radEqToEx").prop("checked", true);
                    $("#radExToEq").prop("checked", false);
                }




                //if (response.subject == "0") {
                //    $("#radExToEq").prop("checked", true);
                //    $("#radEqToEx").prop("checked", false);
                //}
                //else {
                //    $("#radEqToEx").prop("checked", true);
                //    $("#radExToEq").prop("checked", false);
                //}
                $("#emtryDocument").css("display", "none");
            }
            else {
                $("#lbControlNoIntra").text("-");
                $("#lbDateIntra").text("-");
                $("#lbJobNumberIntra").text("-");
                $("#lbPartNoIntra").text("-");
                $("#lnPartNameIntra").text("-");
                $("#lbJobTypeIntra").text("-");
                $("#lbJobClassifyIntra").text("-");

                $("#lbQtyIntra").text("-");
                $("#lbDesignCostIntra").text("-");
                $("#lbPriceIntra").text("-");
                $("#lbChageWCIntra").text("-");
                $("#lbAccountCodeIntra").text("-");
                $("#bBGCodeIntra").text("-");
                $("#lbSubledgerIntra").text("-");
                $("#lbPriceTdmIntra").text("-");


                $("#txtWCIntra").val("-");
                $("#txtAccountCodeIntra").val("-");
                $("#txtBGCodeIntra").val("-");
                $("#txtSubledgerIntra").val("-");
                $("#emtryDocument").css("display", "block");
            }
            setApprovalIntraCompany(JobNumber);

            $('#modalDetailJob').modal('show');
            Swal.close();

        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            if (error.status == "405") {
                alert(error.responseText); // แสดง error message ใน console''

            }
            if (error.status == "404") {
                alert(error.statusText); // แสดง error message ใน console''

            }
            if (error.status == "401") {
                alert(error.statusText);
                alert("Time out. Please logout and login again.");
            }
            checkApi = false;
            Swal.close()
        }
    });
}
function setApprovalIntraCompany(jobID) {

    $("#lbPrepareIntra").html("-" + "<br/>" + "-");
    $("#lbCheckIntra").html("-" + "<br/>" + "-");
    $("#lbApproveIntra").html("-" + "<br/>" + "-");
    $("#lbAcceptIntra").html("-" + "<br/>" + "-");

    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/IntraCompany/GetApprovalIntraCompany", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(jobID), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        async: false,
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
            $("#lbPrepareIntra").html(response[0].firstName + "<br/>" + response[0].dateApprove);
            $("#lbCheckIntra").html(response[1].firstName + "<br/>" + response[1].dateApprove);
            $("#lbApproveIntra").html(response[2].firstName + "<br/>" + response[2].dateApprove);
            $("#lbAcceptIntra").html(response[3].firstName + "<br/>" + response[3].dateApprove);

            new DataTable('#tbApprovalIntra', {

                //responsive: true,
                //orderable: false,
                dom: 't',
                pageLength: 50,
                // responsive: true,
                autoWidth: false,
                //  stateSave: true,
                destroy: true,
                data: response,
                columnDefs: [
                    {
                        targets: 0,
                        width: "3%",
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
                        width: "20%",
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

            //  Swal.close()

        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

function generatePDF() {
    const element = document.getElementById('content-to-pdf');

    html2pdf()
        .set({
            margin: 1,
            filename: 'myfile.pdf',
            image: { type: 'jpeg', quality: 0.98 },
            html2canvas: { scale: 2 },
            jsPDF: {
                unit: 'mm', format: 'a4', orientation: 'portrait'
            }
        })
        .from(element)
        .save();
}
$(document).ready(function () {
    $("#menuOverAll").addClass("nav-link dropdown-toggle show active");
    bindData();
    new DataTable('#example', {
        responsive: true
    });
    new DataTable('#tbPartList', {
        dom: 't',
        responsive: false,
        destroy: true,
        //  scrollX: true
    });
    new DataTable('#tbJudement', {
        dom: 't',
        responsive: false
    });
    new DataTable('#tbCostEvalution', {
        dom: 't',
        responsive: false
    });
    //new DataTable('#tbApproval', {
    //    dom: 't',
    //    responsive: false
    //});
    $('#reservationdate').datetimepicker({
        format: 'DD-MM-YYYY'
    });

    //$('body').on('click', '#btnDownloadDrawing', function () {


    //    if ($("#lbJobClassify").text() == "INHOUSE_MODIFY" || $("#lbJobClassify").text() == "INHOUSE_REPAIR") {
    //        downloadDrawing($("#hiddenOrderId").val());
    //    }
    //    else {
    //        DownloadDrawingNR($("#lbPartNo").text());
    //    }


    //});
    //$('body').on('click', '#btnDownloadInspection', function () {

    //    if ($("#lbJobClassify").text() == "INHOUSE_MODIFY" || $("#lbJobClassify").text() == "INHOUSE_REPAIR") {
    //        downloadInspection($("#hiddenOrderId").val());
    //    }
    //    else {
    //        DownloadInspectionNR($("#lbPartNo").text());
    //    }

    //});
    //$('body').on('click', '#btnDownloadEstimate', function () {
    //    if ($("#lbJobClassify").text() == "INHOUSE_MODIFY" || $("#lbJobClassify").text() == "INHOUSE_REPAIR") {
    //        downloadEstimateCost($("#hiddenOrderId").val());
    //    }
    //    else {
    //        DownloadEstimateCostNR($("#lbPartNo").text());
    //    }

    //});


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

    $('body').on('click', '#btnExportJob', function () {
        //html2canvas(document.getElementById('DivJobTDM')).then(canvas => {
        //    const imgData = canvas.toDataURL('application/png'); // แปลงเป็น data URL
        //    const link = document.createElement('a');
        //    link.download = 'my-image.png'; // ตั้งชื่อไฟล์
        //    link.href = imgData;
        //    link.click();
        //});
        const element = document.getElementById('DivJobTDM');
        html2pdf()
            .set({
                margin: [10,1,1,1],
                filename: 'my-document.pdf',
                image: { type: 'jpeg', quality: 0.98 },
                html2canvas: { scale: 2 },
                jsPDF: { unit: 'mm', format: [450, 390], orientation: 'landscape' },
                //jsPDF: { unit: 'mm', format: "a3", orientation: 'landscape' },
               
            })
            .from(element)
            .save();
    });
    $('body').on('click', '#btnExportDeliverySlip', function () {
        //html2canvas(document.getElementById('DivJobTDM')).then(canvas => {
        //    const imgData = canvas.toDataURL('application/png'); // แปลงเป็น data URL
        //    const link = document.createElement('a');
        //    link.download = 'my-image.png'; // ตั้งชื่อไฟล์
        //    link.href = imgData;
        //    link.click();
        //});
        const element = document.getElementById('DivDeliverySlip');
        html2pdf()
            .set({
                margin: [10, 1, 1, 1],
                filename: 'my-document.pdf',
                image: { type: 'jpeg', quality: 0.98 },
                html2canvas: { scale: 2 },
                jsPDF: { unit: 'mm', format: [300, 500], orientation: 'landscape' },
                //jsPDF: { unit: 'mm', format: "a3", orientation: 'landscape' },

            })
            .from(element)
            .save();
    });
});