

function bindData() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlip", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("1"), // ส่งข้อมูลแบบ JSON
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
                autoWidth: false,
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
                        // title: "Target return",
                        width: "5%",
                        data: function (row, type, val, meta) {
                            return row.unit;
                        }
                    },
                    {
                        targets: 7,
                        //title: "Status",
                        width: "5%",
                        data: function (row, type, val, meta) {
                            return row.unitPrice;
                        }
                    },
                    {
                        targets: 8,
                        // title: "Reason",
                        width: "10%",
                        data: function (row, type, val, meta) {
                            return row.amount;
                        }
                    },
                    {
                        targets: 9,
                        // title: "Reason",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.model3D;
                        }
                    },
                    {
                        targets: 10,
                        // title: "Reason",
                        // width: "10%",
                        data: function (row, type, val, meta) {
                            return row.deliveryDate;
                        }
                    },
                    {
                        targets: 11,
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
function setDetail__(IssueNo) {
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
                $("#lbJobNumber").text(response.jobNumber);
                $("#lbOrderNo").text(response.orderNumber);
                $("#lbPartName").text(response.partName);
                $("#lbPartNo").text(response.partNo);
                $("#lbQty").text(response.qty);
                $("#lbUnit").text(response.unit);
                $("#lbUnitPrice").text(response.unitPrice);
               
                $("#lbContact").text(response.contactPers);
                $("#lbIssueDate").text(response.IssueDate);
                $("#lbResult").text(response.inspectionResult);
                $("#lbRemark").text(response.remark);
                $("#txtDeliverySlipNumber").val(response.issueNo);
                $("#lbAttentionDiv").text(response.attention);

                $("#lbQty").text(response.qty);
                var designCost = parseFloat(response.designCost);
                $("#lbDesignCost").text(formatCurrency(designCost));
                $("#lbChageWC").text(response.chargeWC);
                $("#lbAccountCode").text(response.accountCode);
                $("#lbBGCode").text(response.budgetCode);
                $("#lbSubledger").text(response.subledger);
                var totalAmountTdm = parseFloat(response.unitPrice) + parseFloat(designCost);
                $("#lbAmount").text(formatCurrency(response.amount));
                $("#lbTotalAmount").text(formatCurrency(response.totalAmount)); 
                $("#lbTotalAmountTdm").text(formatCurrency(response.unitPrice)); 
                $("#lbTotalAmountPde").text(formatCurrency(response.amountPde));
                $("#lbEstPriceTdm").text(formatCurrency(response.totalCost));
                var actualPriceTdm = parseFloat(response.unitPrice)
                $("#lbActualPriceTdm").text(formatCurrency(actualPriceTdm));
                $("#txtDifReason").val(response.reasonCostDif); 
                
                setApproval(response.issueNo);
            }
            else {
                $("#lbJobNumber").text("-");
                $("#lbOrderNo").text("-");
                $("#lbPartName").text("-");
                $("#lbPartNo").text("-");
                $("#lbQty").text("-");
                $("#lbUnit").text("-");
                $("#lbUnitPrice").text("-");
                $("#lbAmount").text("-");
                $("#lbContact").text("-");
                $("#lbIssueDate").text("-");
                $("#lbResult").text("-");
                $("#lbRemark").text("-");
                $("#txtDeliverySlipNumber").val("-");
                $("#lbAttentionDiv").text("-");
                setApproval("-");
            }

          
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });

    

    $('#modalDeliverySlip').modal('show');
}

function setDetail(IssueNo) {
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

                $("#hiddentUrgent").val(response.urgent);
                $("#lbJobNumber").text(response.jobNumber);
                $("#lbOrderNo").text(response.orderNumber);
                $("#lbPartName").text(response.partName);
                $("#lbPartNo").text(response.partNo);
                $("#lbQty").text(response.qty);
                $("#lbUnit").text(response.unit);
                $("#lbUnitPrice").text(response.unitPrice);

                $("#lbContact").text(response.contactPers);
                $("#lbIssueDate").text(response.IssueDate);
                $("#lbResult").text(response.inspectionResult);
                $("#lbRemark").text(response.remark);
                $("#txtDeliverySlipNumber").val(response.issueNo);
                $("#lbAttentionDiv").text(response.attention);

                $("#lbQty").text(response.qty);
                var designCost = parseFloat(response.designCost);
                $("#lbDesignCost").text(formatCurrency(designCost));
                $("#lbChageWC").text(response.chargeWC);
                $("#lbAccountCode").text(response.accountCode);
                $("#lbBGCode").text(response.budgetCode);
                $("#lbSubledger").text(response.subledger);
                var totalAmountTdm = parseFloat(response.unitPrice) + parseFloat(designCost);
                $("#lbAmount").text(formatCurrency(response.amount));
                $("#lbTotalAmount").text(formatCurrency(totalAmountTdm));
                $("#lbTotalAmountTdm").text(formatCurrency(totalAmountTdm));
                $("#lbTotalAmountPde").text(formatCurrency(response.estUnitPrice));
                $("#lbEstPriceTdm").text(formatCurrency(response.totalCost));
                var actualPriceTdm = parseFloat(response.unitPrice)
                $("#lbActualPriceTdm").text(formatCurrency(actualPriceTdm));
                $("#txtDifReason").val(response.reasonCostDif);
                $("#lbRemarkDesignCost").text("Design cost " + formatCurrency(designCost) + " THB");
                setApproval(response.issueNo);
            }
            else {
                $("#lbJobNumber").text("-");
                $("#lbOrderNo").text("-");
                $("#lbPartName").text("-");
                $("#lbPartNo").text("-");
                $("#lbQty").text("-");
                $("#lbUnit").text("-");
                $("#lbUnitPrice").text("-");
                $("#lbAmount").text("-");
                $("#lbContact").text("-");
                $("#lbIssueDate").text("-");
                $("#lbResult").text("-");
                $("#lbRemark").text("-");
                $("#txtDeliverySlipNumber").val("-");
                $("#lbAttentionDiv").text("-");
                setApproval("-");
            }


            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });



    $('#modalDeliverySlip').modal('show');
}
function setApproval(jobID) {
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


            
            $("#lbSending").html(response[0].firstName);
            $("#lbTdmIssue").html(response[0].firstName + "<br/>" + response[0].dateApprove);
            $("#lbTdmCheck").html(response[1].firstName + "<br/>" + response[1].dateApprove);
            $("#lbPdeReceive").html(response[2].firstName + "<br/>" + response[2].dateApprove);
            $("#lbPdeAccept").html(response[4].firstName + "<br/>" + response[4].dateApprove);
            $("#lbTdmClose1").html(response[5].firstName + "<br/>" + response[5].dateApprove);
            $("#lbTdmClose2").html(response[6].firstName + "<br/>" + response[6].dateApprove);
            new DataTable('#tbApproval', {

                //responsive: true,
                //orderable: false,
                autoWidth: false,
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
                        width: "10%",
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
                        width: "30%",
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
function validation() {
    $('#modalDeliverySlip').validate({
        rules: {
            txtDeliverySlipNumber: {
                required: true,
                //email: true,
            },
            //txtPOIssueDate: {
            //    required: true,
            //    //email: true,
            //}
        },
        messages: {
            txtDeliverySlipNumber: {
                required: "Please enter Issue No",
            },
            //txtPOIssueDate: {
            //    required: "Please enter PO Date",
            //},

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
    $("#menuTopDeliverySlip").addClass("nav-link dropdown-toggle show active");
    $("#divDeliverySlip").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuCheckDeli").addClass("dropdown-item active");
    bindData();

    $('body').on('click', '#btnIssueDeliverySlip', function () {

        if (!$("#modalDeliverySlip").valid()) {
            return false;
        }
        if (!confirm("Are you sure !")) {
            return false;
        }

        const data = {
            IssueNo: $("#txtDeliverySlipNumber").val(),
            IssueDate: $("#lbIssueDate").text(),
            Division: $("#lbAttentionDiv").text(),
            DivContactName: $("#lbContact").text(),
            Attention: $("#lbAttentionDiv").text(),
            AttentionContactName: "",
            JobNumber: $("#lbJobNumber").text(),
            OrderNumber: $("#lbOrderNo").text(),
            InspectionResult: "",
            Remark: "",
            CurrentStatusId: "2",
            IssueDelivery: '021864',
        };

        $.ajax({
            type: "POST", // ส่ง request แบบ POST
            url: "/DeliverySlip/Check", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                            $('#modalDeliverySlip').modal('toggle');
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

        if (cookieObj.band != "J3" && cookieObj.band != "J4" && cookieObj.band != "ADMIN") {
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
            confirmButtonText: "Yes, Approve Delivery Slip !",
            cancelButtonText: "No, Return Delivery Slip !",
            reverseButtons: false
        }).then((result) => {
            if (result.isConfirmed) {

               
                if (!confirm("Are you sure !")) {
                    return false;
                }

                const data = {
                    IssueNo: $("#txtDeliverySlipNumber").val(),
                    IssueDate: $("#lbIssueDate").text(),
                    Division: $("#lbAttentionDiv").text(),
                    DivContactName: $("#lbContact").text(),
                    Attention: $("#lbAttentionDiv").text(),
                    AttentionContactName: "",
                    JobNumber: $("#lbJobNumber").text(),
                    OrderNumber: $("#lbOrderNo").text(),
                    InspectionResult: "",
                    Remark: "",
                    CurrentStatusId: "2",
                    IssueDelivery: cookieObj.empno,
                    UnitPriceTdm : $("#lbUnitPrice").text()
                };

                $.ajax({
                    type: "POST", // ส่ง request แบบ POST
                    url: "/DeliverySlip/Check", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                                    $('#modalDeliverySlip').modal('toggle');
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
                    error: function (error, status, xhr) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

                        alert(error.responseText)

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
                            IssueNo: $("#txtDeliverySlipNumber").val(),
                            IssueDate: $("#lbIssueDate").text(),
                            Division: $("#lbAttentionDiv").text(),
                            DivContactName: $("#lbContact").text(),
                            Attention: $("#lbAttentionDiv").text(),
                            AttentionContactName: "",
                            JobNumber: $("#lbJobNumber").text(),
                            OrderNumber: $("#lbOrderNo").text(),
                            InspectionResult: "",
                            Remark: result.value,
                            CurrentStatusId: "101",
                            IssueDelivery: cookieObj.empno,
                        };
                        $.ajax({
                            type: "POST", // ส่ง request แบบ POST
                            url: "/DeliverySlip/Return", // URL ของ API endpoint ที่ต้องการเรียกใช้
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
                                            $('#modalDeliverySlip').modal('toggle');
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
                    }
                });
            }
        });


    });

    
});