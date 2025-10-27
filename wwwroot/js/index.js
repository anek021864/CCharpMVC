
 
let myChartMonth = null; // ตัวแปรสำหรับเก็บอ้างอิงถึงแผนภูมิ
let myChartYear = null; // ตัวแปรสำหรับเก็บอ้างอิงถึงแผนภูมิ
function chartMonth() {

 
   
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Home/GetSummaryOfMonth", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify($("#slYear").val()), // ส่งข้อมูลแบบ JSON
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
            var dataset = [];



            var m01 = 0;
            var m02 = 0;
            var m03 = 0;
            var m04 = 0;
            var m05 = 0;
            var m06 = 0;
            var m07 = 0;
            var m08 = 0;
            var m09 = 0;
            var m10 = 0;
            var m11 = 0;
            var m12 = 0;



            for (i = 0; i < response.length; i++) {
                m01 += response[i]["m01"];
                m02 += response[i]["m02"];
                m03 += response[i]["m03"];
                m04 += response[i]["m04"];
                m05 += response[i]["m05"];
                m06 += response[i]["m06"];
                m07 += response[i]["m07"];
                m08 += response[i]["m08"];
                m09 += response[i]["m09"];
                m10 += response[i]["m10"];
                m11 += response[i]["m11"];
                m12 += response[i]["m12"];
            }
            var tempData = {};
            $.extend(tempData, {
                type: "line",
                label: "Total",
                data: [m01, m02, m03, m04, m05, m06, m07, m08, m09, m10, m11, m12]

            });
            dataset.push(tempData);



            for (i = 0; i < response.length; i++) {
                var tempData = {};
                $.extend(tempData, {

                    type: "bar",
                    label: response[i]["jobType"],
                    data: [response[i]["m01"], response[i]["m02"], response[i]["m03"], response[i]["m04"], response[i]["m05"]
                        , response[i]["m06"], response[i]["m07"], response[i]["m08"], response[i]["m09"]
                        , response[i]["m10"], response[i]["m11"], response[i]["m12"]],
                    datalabels: {
                        display: false,


                    }

                });
                dataset.push(tempData);
            }









            var _data = {
                labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"],
                datasets: dataset

                //datasets: [
                //    {
                //        type: "line",
                //        label: "Spare part (JS)",
                //        data: [55, 140, 230, 290, 320, 340, 350, 150, 270, 330, 300, 400],
                //        backgroundColor: "rgba(255, 156, 255, .15)"
                //    },
                //    {
                //        type: "bar",
                //        label: "Assembly Jig (JA)",
                //        data: [15, 30, 55, 65, 60, 80, 95, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .7)"
                //    },
                //    {
                //        type: "bar",
                //        label: "Automation Jig (JU)",
                //        data: [8, 35, 40, 60, 70, 55, 75, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .5)"
                //    },
                //    {
                //        type: "bar",
                //        label: "Deep pallet Jig (JD)",
                //        data: [12, 25, 45, 55, 65, 70, 60, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .3)"
                //    }
                //    , {
                //        type: "bar",
                //        label: "Inspection Jig (JI)",
                //        data: [12, 25, 45, 55, 65, 70, 60, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .2)"
                //    }
                //    , {
                //        type: "bar",
                //        label: "Spare part (JS)",
                //        data: [12, 25, 45, 55, 65, 70, 60, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .1)"
                //    },

                //]
            };



            // Worldwide Sales Chart

            
            var ctx1 = $("#month-summary").get(0).getContext("2d");

            // ทำลายแผนภูมิเก่าถ้ามี
            if (myChartMonth) {
                myChartMonth.destroy();
            }
            myChartMonth =  new Chart(ctx1, {
                data: _data,
                options: {
                    //responsive: true,
                    scales: {
                        x: {
                            stacked: true,
                        },
                        y: {
                            stacked: true,

                        }
                    },
                    plugins: {
                        colorschemes: {
                            scheme: 'brewer.Paired12'
                        },
                        datalabels: {
                            //color:
                            //    'black',
                            font: {
                                weight: 'bold'
                            }
                        }
                    }
                },
                plugins: [ChartDataLabels],

            });


            //Swal.Close();
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });



}
function chartYear() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Home/GetSummaryOfYear", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify($("#slYear").val()), // ส่งข้อมูลแบบ JSON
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
            var dataset = [];



            var qty = 0;
            //var m02 = 0;
            //var m03 = 0;
            //var m04 = 0;
            //var m05 = 0;
            //var m06 = 0;
            //var m07 = 0;
            //var m08 = 0;
            //var m09 = 0;
            //var m10 = 0;
            //var m11 = 0;
            //var m12 = 0;



            for (i = 0; i < response.length; i++) {
                qty += response[i]["qty"];

            }
            var tempData = {};
            $.extend(tempData, {
                type: "line",
                label: "Total",
                data: [qty],
                datalabels: {
                    //color:
                    //    'blue',
                    font: {
                        weight: 'bold'
                    },
                    anchor:'start'
                }
            });
            dataset.push(tempData);
            for (i = 0; i < response.length; i++) {
                var tempData = {};
                $.extend(tempData, {

                    type: "bar",
                    label: response[i]["jobType"],
                    data: [response[i]["qty"]],
                    datalabels: {
                        display: false,
                         
                        
                    }

                });
                dataset.push(tempData);
            }









            var _data = {
                labels: ["Total"],
                datasets: dataset

                //datasets: [
                //    {
                //        type: "line",
                //        label: "Spare part (JS)",
                //        data: [55, 140, 230, 290, 320, 340, 350, 150, 270, 330, 300, 400],
                //        backgroundColor: "rgba(255, 156, 255, .15)"
                //    },
                //    {
                //        type: "bar",
                //        label: "Assembly Jig (JA)",
                //        data: [15, 30, 55, 65, 60, 80, 95, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .7)"
                //    },
                //    {
                //        type: "bar",
                //        label: "Automation Jig (JU)",
                //        data: [8, 35, 40, 60, 70, 55, 75, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .5)"
                //    },
                //    {
                //        type: "bar",
                //        label: "Deep pallet Jig (JD)",
                //        data: [12, 25, 45, 55, 65, 70, 60, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .3)"
                //    }
                //    , {
                //        type: "bar",
                //        label: "Inspection Jig (JI)",
                //        data: [12, 25, 45, 55, 65, 70, 60, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .2)"
                //    }
                //    , {
                //        type: "bar",
                //        label: "Spare part (JS)",
                //        data: [12, 25, 45, 55, 65, 70, 60, 30, 55, 65, 60, 80],
                //        //backgroundColor: "rgba(0, 156, 255, .1)"
                //    },

                //]
            };



            // Worldwide Sales Chart
            var ctx1 = $("#year-summary").get(0).getContext("2d");


            // ทำลายแผนภูมิเก่าถ้ามี
            if (myChartYear) {
                myChartYear.destroy();
            }
            myChartYear = new Chart(ctx1, {

                data: _data,
                options: {
                    //responsive: true,
                    scales: {
                        x: {
                            stacked: true,
                        },
                        y: {
                            stacked: true
                        }
                    },
                    plugins: {
                        colorschemes: {
                            scheme: 'brewer.Paired12'
                        }

                    }
                },
                plugins: [ChartDataLabels],
                
            });
            //Swal.Close();
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function setJobRequest() {

}
function setJobWaitPO() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Home/GetDataJobRequestWaitIssuePO", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify($("#slYear").val()), // ส่งข้อมูลแบบ JSON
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

            $("#lbCountWaitPO").text(response.length);
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}
function setCloseJob() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/Home/GetSummaryJobStatus", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("13," + $("#slYear").val() +""), // ส่งข้อมูลแบบ JSON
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

            $("#lbCountCloseJob").text(response.length);
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

function setWaitPDEComfirmJob() {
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

            $("#lbCountWaitPDEConfirm").text(response.length);
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}

function setWaitEstimateCost() {
    $.ajax({
        type: "POST", // ส่ง request แบบ POST
        url: "/NormalCase/GetDataJobRequest", // URL ของ API endpoint ที่ต้องการเรียกใช้
        data: JSON.stringify("4,101"), // ส่งข้อมูลแบบ JSON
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

            $("#lbCountWaitEstimateCost").text(response.length);
        },
        error: function (error, t, u) { // ถ้าเกิด error ในการส่ง request ให้ทำงานในฟังก์ชันนี้

            alert(error)

        }
    });
}


function greetPerson(person) {
    console.log("Hello, " + person.name + "!");
    console.log("You are " + person.age + " years old.");
}
$(document).ready(function () {



    var personObject = {
        name: "Alice",
        age: 30
    };
    var dateNow = moment().format("YYYY");

    $("#slYear").val(dateNow)
    greetPerson(personObject);
    $("#menuDashboard").addClass("nav-link dropdown-toggle show active");
    chartMonth();
    chartYear();
    setJobWaitPO();
    setCloseJob();
    setWaitPDEComfirmJob();
    setWaitEstimateCost();
    $("#slYear").change(function () {
        chartMonth();
        chartYear();
        setJobWaitPO();
        setCloseJob();
        setWaitPDEComfirmJob();
        setWaitEstimateCost();
    });
    

});