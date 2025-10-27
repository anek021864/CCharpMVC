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

    const data = {
        JobNumber: "",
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
        ApproveNext: cookieObj.empno,
        CurrentStatusId: "10,1005"
    };


    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Approve/GetDataJobRequestWaitFM", // URL ของ API endpoint ที่ต้องการเรียกใช้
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

            alert(error)

        }
    });
}


function downloadDrawing(orderId) {
    //   วิธีเรียกใช้ Api download drawing
    var jsonData1 = JSON.stringify(orderId);
    // ตั้งค่า options สำหรับการ fetch
    const options = {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
    };
    Swal.fire({
        title: "Download data!",
        html: "Please wait",
        timerProgressBar: true,
        didOpen: () => {
            Swal.showLoading();
        }

    });
    // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
    fetch('/NormalCase/DownloadDrawing', options)
        .then(response => response.blob()) // แปลง response เป็น blob
        .then(blob => {
            // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
            const url = window.URL.createObjectURL(blob);

            // สร้าง element สำหรับลิงก์ดาวน์โหลด
            const downloadLink = document.createElement('a');
            downloadLink.href = url;
            downloadLink.download = 'drawing.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
            document.body.appendChild(downloadLink);

            // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
            downloadLink.click();

            // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
            document.body.removeChild(downloadLink);

            // ลบ URL object ออกจากหน่วยความจำ
            window.URL.revokeObjectURL(url);
            Swal.close();
        })
        .catch(error => {
            // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
            Swal.close();
        });

}
function downloadInspection(orderId) {
    //   วิธีเรียกใช้ Api download drawing
    var jsonData1 = JSON.stringify(orderId);
    // ตั้งค่า options สำหรับการ fetch
    const options = {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
    };
    Swal.fire({
        title: "Download data!",
        html: "Please wait",
        timerProgressBar: true,
        didOpen: () => {
            Swal.showLoading();
        }

    });
    // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
    fetch('/NormalCase/DownloadInspection', options)
        .then(response => response.blob()) // แปลง response เป็น blob
        .then(blob => {
            // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
            const url = window.URL.createObjectURL(blob);

            // สร้าง element สำหรับลิงก์ดาวน์โหลด
            const downloadLink = document.createElement('a');
            downloadLink.href = url;
            downloadLink.download = 'inspection-standard.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
            document.body.appendChild(downloadLink);

            // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
            downloadLink.click();

            // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
            document.body.removeChild(downloadLink);

            // ลบ URL object ออกจากหน่วยความจำ
            window.URL.revokeObjectURL(url);
            Swal.close();
        })
        .catch(error => {
            // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
            Swal.close();
        });

}
function downloadEstimateCost(orderId) {
    //   วิธีเรียกใช้ Api download drawing
    var jsonData1 = JSON.stringify(orderId);
    // ตั้งค่า options สำหรับการ fetch
    const options = {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
    };
    Swal.fire({
        title: "Download data!",
        html: "Please wait",
        timerProgressBar: true,
        didOpen: () => {
            Swal.showLoading();
        }

    });
    // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
    fetch('/NormalCase/DownloadEstimateCost', options)
        .then(response => response.blob()) // แปลง response เป็น blob
        .then(blob => {
            // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
            const url = window.URL.createObjectURL(blob);

            // สร้าง element สำหรับลิงก์ดาวน์โหลด
            const downloadLink = document.createElement('a');
            downloadLink.href = url;
            downloadLink.download = 'estimate-cost.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
            document.body.appendChild(downloadLink);

            // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
            downloadLink.click();

            // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
            document.body.removeChild(downloadLink);

            // ลบ URL object ออกจากหน่วยความจำ
            window.URL.revokeObjectURL(url);
            Swal.close();
        })
        .catch(error => {
            // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
            Swal.close();
        });

}



function DownloadDrawingNR(JigCode, WcRequest) {
    var URLAPI = 'http://pde-db-test:1035/'
    if (WcRequest == "N560" || WcRequest == "N563") {
        URLAPI = 'http://pde-db-test:1025/'
    }
    //   วิธีเรียกใช้ Api download drawing

    var jsonData1 = JSON.stringify(JigCode);
    // ตั้งค่า options สำหรับการ fetch
    const options = {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
    };
    Swal.fire({
        title: "Download data!",
        html: "Please wait",
        timerProgressBar: true,
        didOpen: () => {
            Swal.showLoading();
        }

    });
    // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
    fetch(URLAPI + 'Process2/DownloadDrawing', options)
        .then(response => response.blob()) // แปลง response เป็น blob
        .then(blob => {
            // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
            const url = window.URL.createObjectURL(blob);

            // สร้าง element สำหรับลิงก์ดาวน์โหลด
            const downloadLink = document.createElement('a');
            downloadLink.href = url;
            downloadLink.download = 'drawing.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
            document.body.appendChild(downloadLink);

            // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
            downloadLink.click();

            // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
            document.body.removeChild(downloadLink);

            // ลบ URL object ออกจากหน่วยความจำ
            window.URL.revokeObjectURL(url);
            Swal.close();
        })
        .catch(error => {
            // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
            alert(error);
            Swal.close();
        });

}
function DownloadInspectionNR(JigCode, WcRequest) {
    var URLAPI = 'http://pde-db-test:1035/'
    if (WcRequest == "N560" || WcRequest == "N563") {
        URLAPI = 'http://pde-db-test:1025/'
    }
 
    var jsonData1 = JSON.stringify(JigCode);
    // ตั้งค่า options สำหรับการ fetch
    const options = {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
    };
    Swal.fire({
        title: "Download data!",
        html: "Please wait",
        timerProgressBar: true,
        didOpen: () => {
            Swal.showLoading();
        }

    });
    // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
    fetch(URLAPI + 'Process2/DownloadInspectionFile/', options)
        .then(response => response.blob()) // แปลง response เป็น blob
        .then(blob => {
            // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
            const url = window.URL.createObjectURL(blob);

            // สร้าง element สำหรับลิงก์ดาวน์โหลด
            const downloadLink = document.createElement('a');
            downloadLink.href = url;
            downloadLink.download = 'inspection-standard.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
            document.body.appendChild(downloadLink);

            // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
            downloadLink.click();

            // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
            document.body.removeChild(downloadLink);

            // ลบ URL object ออกจากหน่วยความจำ
            window.URL.revokeObjectURL(url);
            Swal.close();
        })
        .catch(error => {
            // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
            alert(error);
            Swal.close();
        });

}
function DownloadEstimateCostNR(JigCode, WcRequest) {
    var URLAPI = 'http://pde-db-test:1035/'
    if (WcRequest == "N560" || WcRequest == "N563") {
        URLAPI = 'http://pde-db-test:1025/'
    }
    //   วิธีเรียกใช้ Api download drawing
    var jsonData1 = JSON.stringify(JigCode);
    // ตั้งค่า options สำหรับการ fetch
    const options = {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
    };
    Swal.fire({
        title: "Download data!",
        html: "Please wait",
        timerProgressBar: true,
        didOpen: () => {
            Swal.showLoading();
        }

    });
    // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
    fetch(URLAPI + 'Process2/DownloadEstimateCostFile', options)
        .then(response => response.blob()) // แปลง response เป็น blob
        .then(blob => {
            // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
            const url = window.URL.createObjectURL(blob);

            // สร้าง element สำหรับลิงก์ดาวน์โหลด
            const downloadLink = document.createElement('a');
            downloadLink.href = url;
            downloadLink.download = 'estimate-cost.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
            document.body.appendChild(downloadLink);

            // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
            downloadLink.click();

            // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
            document.body.removeChild(downloadLink);

            // ลบ URL object ออกจากหน่วยความจำ
            window.URL.revokeObjectURL(url);
            Swal.close();
        })
        .catch(error => {
            // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
            alert(error);
            Swal.close();
        });

}
$(document).ready(function () {
    $("#menuTopNormalCase").addClass("nav-link dropdown-toggle show active");
    $("#divNormal").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuFMApprove").addClass("dropdown-item active");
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
    new DataTable('#tbApproval', {
        dom: 't',
        responsive: false
    });
    $('#reservationdate').datetimepicker({
        format: 'DD-MM-YYYY'
    });
    

    $('body').on('click', '#btnFMApproveUrgent', function () {


      



    });
    $('body').on('click', '#btnFMApprove', function () {


     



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






    $('body').on('click', '#btnConfirm', function () {

        if (cookieObj.band != "FM" && cookieObj.band != "ADMIN") {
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
            cancelButtonText: "No, Cancel Job Request!",
            confirmButtonText: "Yes, Approve Job Request!",
        }).then((result) => {
            if (result.isConfirmed) {

                if (!confirm("Are you sure !")) {
                    return false;
                }

                var statusId = "10.1";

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
                    CurrentStatusId: statusId
                };

                $.ajax({
                    type: "POST", // ส่ง request แบบ POST
                    url: "/Approve/CEOApprove", // URL ของ API endpoint ที่ต้องการเรียกใช้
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

                        alert(response)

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
                            CurrentStatusId: "102"
                        };

                        $.ajax({
                            type: "POST", // ส่ง request แบบ POST
                            url: "/NormalCase/ManamentSendBack", // URL ของ API endpoint ที่ต้องการเรียกใช้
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

        if (cookieObj.band != "FM" && cookieObj.band != "ADMIN") {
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
            cancelButtonText: "No, Cancel Job Request!",
            confirmButtonText: "Yes, Approve Job Request!",
        }).then((result) => {
            if (result.isConfirmed) {

                if (!confirm("Are you sure !")) {
                    return false;
                }

                var statusId = "1006";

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
                    CurrentStatusId: statusId
                };

                $.ajax({
                    type: "POST", // ส่ง request แบบ POST
                    url: "/Approve/CEOApprove", // URL ของ API endpoint ที่ต้องการเรียกใช้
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

                        alert(response)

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


});