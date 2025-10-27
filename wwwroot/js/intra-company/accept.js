function setData(JobNumber) {
   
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
            $("#lbControlNo").text(response.controlNumber);
            $("#lbDate").text(response.issueDate);
            $("#lbJobNumber").text(response.jobNumber);
            $("#lbPartNo").text(response.partNo);
            $("#lnPartName").text(response.partName);
            $("#lbJobType").text(response.jobType);
            $("#lbJobClassify").text(response.classify);

            $("#lbQty").text(response.qty);
            $("#lbDesignCost").text(response.designCost);
            $("#lbPrice").text(response.unitPrice);
            $("#lbChageWC").text(response.chargeWC);
            $("#lbAccountCode").text(response.accountCode);
            $("#lbBGCode").text(response.budgetCode);
            $("#lbSubledger").text(response.subledger);
            $("#lbPriceTdm").text(response.unitPriceTdm);


            $("#txtWCIntra").val(response.chargWCIntra);
            $("#txtAccountCodeIntra").val(response.accountCodeIntra);
            $("#txtBGCodeIntra").val(response.budgetCodeIntra);
            $("#txtSubledgerIntra").val(response.subledgerIntra);

            if (response.subject == "0") {
                $("#radExToEq").prop("checked", true);
                $("#radEqToEx").prop("checked", false);
            }
            else {
                $("#radEqToEx").prop("checked", true);
                $("#radExToEq").prop("checked", false);
            }
            setApproval(JobNumber);
       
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

function setApproval(jobID) {
    
    $("#lbPrepare").html("-" + "<br/>" + "-");
    $("#lbCheck").html("-" + "<br/>" + "-");
    $("#lbApprove").html("-" + "<br/>" + "-");
    $("#lbAccept").html("-" + "<br/>" + "-");
   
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
            $("#lbPrepare").html(response[0].firstName + "<br/>" + response[0].dateApprove);
            $("#lbCheck").html(response[1].firstName + "<br/>" + response[1].dateApprove);
            $("#lbApprove").html(response[2].firstName + "<br/>" + response[2].dateApprove);
            $("#lbAccept").html(response[3].firstName + "<br/>" + response[3].dateApprove);
            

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

            //  Swal.close()

        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function bindData() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/IntraCompany/GetWaitAcceptIntraCompany", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("3"), // ส่งข้อมูลแบบ JSON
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
                            return row.controlNumber;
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
                        width: "8%",
                        "data": function (row, type, val, meta) {
                            return "<button type='button' class='btn btn-primary btn-sm'  onclick='setData(" + '"' + row.jobNumber + '"' + ");'><i class='fa fa-caret-square-down'></i> Seemore</button>";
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
    $("#menuTopIntraCompany").addClass("nav-link dropdown-toggle show active");
    $("#divIntraCompany").addClass("dropdown-menu bg-transparent border-0 show");
    $("#menuAcceptIntraCompany").addClass("dropdown-item active");
    bindData();

    $('body').on('click', '#btnAccept', function () {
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
            confirmButtonText: "Yes, Accept Intra Company !",
            cancelButtonText: "Cancel !",
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                 
                const data = {
                    AccountCode: $("#txtAccountCodeIntra").val(),
                    BudgetCode: $("#txtBGCodeIntra").val(),
                    ChargWC: $("#txtWCIntra").val(),
                    ControlNumber: $("#lbControlNo").text(),
                    CurrentStatusId: "4",
                    IssueNo: "",
                    JobNumber: $("#lbJobNumber").text(),
                    Subledger: $("#txtSubledgerIntra").val(),
                    UserId: cookieObj.empno,
                };

                $.ajax({
                    type: "POST", // ส่ง request แบบ POST
                    url: "/IntraCompany/ApproveIntraCompany", // URL ของ API endpoint ที่ต้องการเรียกใช้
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

            } else if (result.dismiss === Swal.DismissReason.cancel) {
                
            }
        });
    });
});