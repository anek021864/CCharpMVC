// normal case
function countEstimate() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("4,101"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //async: true,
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


            $("#countEstimate").html(response.length);
            countMgrCheckJob();
         
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countMgrCheckJob() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("5,1007"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //async: true,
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

            
            $("#countMgrCheckJob").html(response.length);
            countGMApproveJob();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countGMApproveJob() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequestByGM", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("6,1005,1006"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
       // async: true,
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


            $("#countGMApproveJob").html(response.length);
            countFMApproveJob();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

function countFMApproveJob() {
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
        //async: true,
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


            $("#countFMApprove").html(response.length);
            countJ3UpCheckJob();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

function countJ3UpCheckJob() {
    

    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        
        url: "/NormalCase/GetDataJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("1008"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //async: true,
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


            $("#countJ3UpCheckJob").html(response.length);
            countAllNormalCase();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}



function countAllNormalCase() {

    $("#countAllNormalCase").html(parseInt($("#countEstimate").html()) +
        parseInt($("#countMgrCheckJob").html()) +
        parseInt($("#countGMApproveJob").html()) +
        parseInt($("#countFMApprove").html()) +
        parseInt($("#countJ3UpCheckJob").html()) 

        
    );
}

// PDE Confirm
function countPdeConfirm() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequestWaitPdeComfirm", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("7,8,9,10"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countPdeConfirm").html(response.length);
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}


// CEO Approve
function countFMApprove()
{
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
        Psrecheck: cookieObj.empno,
        CurrentStatusId: "10,1005"
    };


    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Approve/GetDataJobRequestWaitFM", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify(data), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countFMApprove").html(response.length);
            countPresidentApprove();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countPresidentApprove()
{
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Approve/GetDataJobRequestWaitPresident", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("10.1"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countPresidentApprove").html(response.length);
            countAllCeoApprove();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countAllCeoApprove() {
    $("#countAllCeoApprove").html(parseInt($("#countFMApprove").html()) + parseInt($("#countPresidentApprove").html()));
}

//PO Running
function countPORunning() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/PORunning/GetDataJobRequestWaitIssuePO", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("10.1"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countPORunning").html(response.length);
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

// Delivery slip
function countIssueDeli() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("11,1010"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
       // sync: true,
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

            $("#countIssueDeli").html(response.length);
            countCheckDeli();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countCheckDeli() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlip", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("1"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countCheckDeli").html(response.length);
            countMgrReCheckDeli();
           
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countMgrReCheckDeli() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlipCostDif", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("2"), // ส่งข้
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countMgrReCheckDeli").html(response.length);

            countClose1Deli();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}





function countInsNg() {
    $.ajax({
      
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlip", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("100"), // ส่งข้อมูลแบบ JSON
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

            $("#countInsNg").html(response.length);
            countWaitSendJig();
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
function countClose1Deli() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlip", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("5.2"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countClose1Deli").html(response.length);
            countClose2Deli();
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countClose2Deli() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlip", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("6"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countClose2Deli").html(response.length);
            countInsNg();
            
            Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countWaitSendJig() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlipWaitSendJobToPde", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("2"), // ส่งข้
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countSendJig").html(response.length);
            countWaitGM();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

function countWaitGM() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlipCostDif", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("2.1"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
        //sync: true,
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

            $("#countGMReCheckDeli").html(response.length);
            countWaitFM();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}


function countWaitFM() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlipWaitFMRecheck", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("2.3"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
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

            $("#countFMReCheckDeli").html(response.length);
            countWaitPresident();
           // Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

function countWaitPresident() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/DeliverySlip/GetDataDeliverySlipWaitPresidentRecheck", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("2.4"), // ส่งข้อมูลแบบ JSON
        contentType: "application/json; charset=utf-8", // ระบุ content type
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

            $("#countPresidentReCheckDeli").html(response.length);
            countAllDeliverySlip();
            //Swal.close()
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function countAllDeliverySlip() {
    $("#countAllDeliverySlip").html(parseInt($("#countIssueDeli").html()) + parseInt($("#countCheckDeli").html())
        + parseInt($("#countClose1Deli").html()) + parseInt($("#countClose2Deli").html()) + parseInt($("#countInsNg").html())
        + parseInt($("#countMgrReCheckDeli").html()) + parseInt($("#countGMReCheckDeli").html())
        + parseInt($("#countFMReCheckDeli").html()) + parseInt($("#countPresidentReCheckDeli").html())
        + parseInt($("#countSendJig").html())
    );
}






// Intra company

function countAcceptIntraCompany() {

    


    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: " http://pde-db-test:1025/OperationManualProcess/GetDepartment", // URL ของ API endpoint ที่ต้องการเรียกใช้
       // data: JSON.stringify("3"), // ส่งข้อมูลแบบ JSON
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

            $("#countAcceptIntraCompany").html(response.length);
            $("#countAllIntraCompany").html(response.length);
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

            if (blob.type != "application/pdf") {
                alert("File not found.");
                return false;
            }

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

            alert("File not found.");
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
            if (blob.type != "application/pdf") {
                alert("File not found.");
                return false;
            }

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
            alert("File not found.");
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

            if (blob.type != "application/pdf") {
                alert("File not found.");
                return false;
            }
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
            alert("File not found.");
            Swal.close();
        });

}
function downloadMoreAttach(orderId) {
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
    fetch('/NormalCase/DownloadMoreAttach', options)
        .then(response =>
            response.blob()) // แปลง response เป็น blob
        .then(blob => {
            // สร้างลิงก์สำหรับดาวน์โหลดไฟล์

            if (blob.type != "application/pdf") {
                alert("File not found.");
                Swal.close();
                return false;
            }
            const url = window.URL.createObjectURL(blob);

            // สร้าง element สำหรับลิงก์ดาวน์โหลด
            const downloadLink = document.createElement('a');
            downloadLink.href = url;
            downloadLink.download = 'more-attach.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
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
            alert("File not found.");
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
    //   วิธีเรียกใช้ Api download drawing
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
    //   วิธีเรียกใช้ Api download drawing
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

function formatCurrency(amount) {
    const formatter = new Intl.NumberFormat('th-TH', {
        style: 'currency',
        currency: 'THB',
        minimumFractionDigits: 2, // จำนวนทศนิยมขั้นต่ำ
        maximumFractionDigits: 2, // จำนวนทศนิยมสูงสุด
    });
    return formatter.format(amount).replace('฿', ''); // ลบสัญลักษณ์ ฿
   // return formatter.format(amount) // ลบสัญลักษณ์ ฿
}
$(document).ready(function () {



    countEstimate();
    countPdeConfirm();
    countFMApprove();
    countPORunning();
    countIssueDeli();
   // countAcceptIntraCompany();

});