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
            setApproval(jobID);

            setDetailSlip(jobID);
            setDetailIntraCompany(jobID);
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
        data: JSON.stringify("10.1"), // ส่งข้อมูลแบบ JSON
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
                            return row.jobNumber;
                        }
                    },
                    {
                        targets: 2,
                        // title: "IT Asset",
                        width: "8%",
                        data: function (row, type, val, meta) {
                            return row.model;
                        }
                    },
                    {
                        targets: 3,
                        // title: "IT Asset",
                        //width: "20%",
                        data: function (row, type, val, meta) {
                            return row.partName;
                        }
                    },
                    {
                        targets: 4,
                        // title: "Rent by",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.partNo;
                        }
                    },
                    {
                        targets: 5,
                        //title: "Tell",
                        width: "3%",
                        data: function (row, type, val, meta) {
                            return row.qty;
                        }
                    },
                    {
                        targets: 6,
                        data: function (row, type, val, meta) {
                            return row.status;
                        }
                    },

                    {
                        targets: 7,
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
                $("#lbAmountSl").text(response.amount);
                $("#lbContact").text(response.contactPers);
                $("#lbIssueDate").text(response.issueDate);
                $("#lbResultSl").text(response.inspectionResult);
                $("#lbRemark").text(response.remark);
                $("#lbAttentionDiv").text(response.attention);
                $("#txtDeliverySlipNumber").val(response.issueNo);
                setApprovalSlip(response.issueNo);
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
                $("#lbPdeReceive").html(response[2].firstName + "<br/>" + response[2].dateApprove);
                $("#lbPdeAccept").html(response[4].firstName + "<br/>" + response[4].dateApprove);
                $("#lbTdmClose1").html(response[5].firstName + "<br/>" + response[5].dateApprove);
                $("#lbTdmClose2").html(response[6].firstName + "<br/>" + response[6].dateApprove);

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
                $("#bBGCodeIntra").text(response.budgetCode);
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

$(document).ready(function () {
    $("#menuTopAdmin").addClass("nav-link dropdown-toggle show active");
    $("#divAdmin").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuAdminJobTdm").addClass("dropdown-item active");
    bindData();
    $('body').on('click', '#btnEditPO', function () {
       

        if (!confirm("Are you sure ?")) {
            return false;
        }
        const data = {
            JobNumber: $("#lbJobNumber").text(),
            OrderNo: $("#txtPO").val(),
            
        };
        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/Administrator/EditOrderNo", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
            error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                alert(error)

            }
        });
    });
});