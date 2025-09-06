var SCEModel;
var url = window.location.origin;
var ctx1;
var ChartID;
var selectSCE = $('#selectSCE');


let scanner = new Instascan.Scanner({ video: document.getElementById('preview'), mirror: false });
Instascan.Camera.getCameras().then(function (cameras) {
    if (cameras.length > 0) {
        scanner.camera = cameras[cameras.length - 1];

    } else {
        console.error('No cameras found.');
    }
}).catch(function (e) {
    console.error(e);
});
scanner.addListener('scan', function (content) {
    var tagNumber = encodeURIComponent(content);
    $.ajax({
        url: url + "/api/SCEEquipment/GetSafetyCriticalEquipmentParts/" + tagNumber,
        type: "GET",
        async: false,
        success: function (data) {
            if (data.m_Item1) {
                SCEModel.mapParts(data);
                scanner.stop();

                $("#openScanModal").modal("hide");
                $("#addDataModal").modal("show");
            }
            else {
                alert("Tag Number :" + content + "is Not Found!!");
            }
        },
        error: function (xhr) {
            console.log(xhr);
        }
    });
    
});

function SCEModel() {
    var self;
    self = this;

	function Score(color, value) {
		var self;
		self = this;
		self.opText = ko.observable('●');
		self.color = ko.observable(color);
		self.value = ko.observable(value);
	}

    function SCEName(chartId, SCEName, totalPart, totalSCE) {
        var self;
        self = this;
        self.chartId = ko.observable(chartId);
        self.SCEName = ko.observable(SCEName);
        self.totalPart = ko.observable(totalPart);
        self.totalSCE = ko.observable(totalSCE);
    }

    function SCEDetail(id, SCECode, SCEName, weight, createdDate, tagNumber) {
        var self;
        self = this;
        self.id = ko.observable(id);
        self.SCECode = ko.observable(SCECode);
        self.SCEName = ko.observable(SCEName);
        self.weight = ko.observable(weight);
        self.createdDate = ko.observable(createdDate);
        self.tagNumber = ko.observable(tagNumber);
        self.inspectionParts = ko.observableArray([]);
    }

    function InspectionSCETable(id, SCElistId, partId, partName, weight, score, totalScore, remark, createdDate, createdBy, modifiedDate, modifiedBy, SCEName, locationId, locationName, subLocation, tagNumber, fileName, contentType, size, data) {
        var self;
        self = this;
        self.id = ko.observable(id);
        self.SCElistId = ko.observable(SCElistId);
        self.partId = ko.observable(partId);
        self.partName = ko.observable(partName);
        self.weight = ko.observable(weight);
        self.score = ko.observable(score);
        self.totalScore = ko.observable(totalScore);
        self.remark = ko.observable(remark);
        self.createdDate = ko.observable(createdDate);
        self.createdBy = ko.observable(createdBy);
        self.modifiedDate = ko.observable(modifiedDate);
        self.modifiedBy = ko.observable(modifiedBy);
        self.SCEName = ko.observable(SCEName);
        self.locationId = ko.observable(locationId);
        self.locationName = ko.observable(locationName);
        self.subLocation = ko.observable(subLocation);
		self.tagNumber = ko.observable(tagNumber);
		self.status = ko.observable((totalScore < 60 ? 'Critical' : (totalScore < 81 ? 'Warning' : 'OK')));
		self.fileName = ko.observable(fileName);
		self.contentType = ko.observable(contentType);
		self.size = ko.observable(size);
		self.data = ko.observable(data);
		self.img = ko.observable('data:' + contentType + ';base64,' + data);
    }

	var SCEListId = 0;
    self.SCEDetailList = ko.observableArray([]);
    self.SCEInfo = ko.observable();
    self.SCEList = ko.observableArray([]);
    self.inspectionList = ko.observableArray([]);
    self.SCEDescription = ko.observable(new SCEDetail(0, "asdd", "###", 0, moment(new Date()).format("YYYY-MM-DD"), "####"));
	self.parts = ko.observableArray([]);
	self.SCEScore = ko.observableArray([new Score('#ff0000', 0), new Score('#ffff00', 50), new Score('#00ff00', 100)]);
	self.SCETemp = ko.observableArray([]);

	self.setScore = function (option, item) {
		ko.applyBindingsToNode(option, { style: { color: item.color, 'font-size': '2em' } }, item);
	}

    self.getSCEList = function () {
        $.ajax({
            url: url + "/api/SCEEquipment/GetSCEEquipmentChart",
            type: "GET",
            async: false,
            success: function (data) {
                self.SCEList(ko.utils.arrayMap(data, function (equipment) {
                    return new SCEName(equipment.ChartID, equipment.SCEName, equipment.TotalPart, equipment.TotalSCE)
                }));
            },
            error: function (xhr) {
                console.log(xhr);
            }
        });
    }

    self.mapParts = function (data) {
        var eqDesc = data.m_Item1;
        var parts = data.m_Item2;

        self.SCEDescription(new SCEDetail(0, "asdd", eqDesc.SCEName, 0, moment(new Date()).format("YYYY-MM-DD"), eqDesc.TagNumber));
        self.SCEDescription().inspectionParts(ko.utils.arrayMap(parts, function (p) {
            return new InspectionSCETable(p.Id, p.SCElistId, p.PartId, p.PartName, p.Weight, p.Score, p.TotalScore, p.Remark, moment(new Date()).format("YYYY-MM-DD"), "", moment(new Date()).format("YYYY-MM-DD"), "", "", 0, "", "", "", "", "", 0, "");
		}));
    }

	self.saveInspection = function () {

        var d = ko.toJSON(self.SCEDescription());

        $.ajax({
            url: "/api/SCEEquipment/SaveSCEInspectionParts/",
            type: "POST",
            dataType: "json",
            contentType: "application/json",
            data: d,
            success: function (data) {
				alert("Success!!");
				self.getSCEDetailList(SCEListId);
                closeModal3();
            },
            error: function (xhr) {
                console.log(xhr);
            }
        });
    }

	self.getSCEDetailList = function (eqListId) {
		$.ajax({
            url: url + "/api/SCEEquipment/GetSCEEquipmentByEquipmentListId/" + eqListId,
			type: "GET",
			success: function (data) {
				self.SCEDetailList(ko.utils.arrayMap(data, function (SCEList) {

					var formattedSCEDate = new Date(SCEList.ModifiedDate);
					const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
					let formattedDate = formattedSCEDate.getDate() + "-" + months[formattedSCEDate.getMonth()] + "-" + formattedSCEDate.getFullYear();
					return new InspectionSCETable(0, SCEList.SCElistId, SCEList.PartId, "", 0, SCEList.Score, SCEList.TotalScore, "", SCEList.CreatedDate, SCEList.CreatedBy, formattedDate, SCEList.ModifiedBy,
						SCEList.SCEName, SCEList.LocationID, SCEList.LocationName, SCEList.SubLocation, SCEList.TagNumber, SCEList.FileName, SCEList.ContentType, SCEList.Size, SCEList.Data);
				}));
				self.SCEInfo(self.SCEDetailList()[self.SCEDetailList().length - 1]);
				drawColor(data[(data.length - 1)].TotalScore);
				var qrcode = new QRCode("qrcode", { width: 100, height: 100} );
				qrcode.makeCode(self.SCEInfo().tagNumber());

				var qrcode2 = new QRCode("qrcode2", { width: 100, height: 100 });
				qrcode2.makeCode(self.SCEInfo().tagNumber());
			}
		});
    };

    self.deleteScore = function (item) {
        $.ajax({
            url: url + "/api/SCEEquipment/DeleteSCEInspectionScore/" + item.SCElistId(),
            type: "DELETE",
            success: function (response) {
                alert("success !");
                location.reload();
            },
            error: function (xhr) {
                alert("Please delete related data first");
            }
        });

    };

    $("#selectSCE").change(function () {
        SCEListId = $(this).val();
        
		self.getSCEDetailList(SCEListId);
    });

	$(document).on("click", ".modalDialog", function () {
		self.SCEDetailList([]);
        var partName = $(this).data('part');
        $.ajax({
            url: url + "/api/SCEEquipment/GetSCEListByNameForDropdown/" + partName,
            type: "GET",
            success: function (data) {
                selectSCE.empty();
                selectSCE.append($("<option></option>").val('').html('Select SECE'));
                $.each(data, function (i, equipment) {
                    selectSCE.append($("<option></option>").val(equipment.Id).html(equipment.SCEName));
                });
            }
        });
    });

    self.getSCEList();
}

SCEModel = new SCEModel();
ko.applyBindings(SCEModel, document.getElementById('equipment'));

Chart.pluginService.register({
    beforeDraw: function (chart) {
        if (chart.config.centerText.display !== null &&
            typeof chart.config.centerText.display !== 'undefined' &&
            chart.config.centerText.display) {
            drawTotals(chart);
        }
    }
});

function drawTotals(chart) {

    let width = chart.chart.width;
    let height = chart.chart.height;
    let ctx = chart.chart.ctx;

    ctx.restore();
    let fontSize = (height / 120).toFixed(2);
    ctx.font = fontSize + "em sans-serif";
    ctx.fillStyle = "rgba(25,25,25,1)";
    ctx.textBaseline = "middle";

    let text = chart.config.centerText.text;
    let textX = Math.round((width - ctx.measureText(text).width) * 0.5);
    let textY = height / 2;
    let subText = chart.config.centerText.subText;
    let subTextX = Math.round((width - ctx.measureText(subText).width) * 0.5);
    let subTextY = (height / 1.5);
    ctx.fillText(text, textX, textY);
    ctx.fillText(subText, subTextX, subTextY);
    ctx.save();

}

function closeModal1() {
    $("#graphDetailModal").modal("hide");
}

function closeModal2() {
    scanner.stop();
    $("#openScanModal").modal("hide");
    $("#graphDetailModal").modal("show");
}

function closeModal3() {
    $("#addDataModal").modal("hide");
    $("#graphDetailModal").modal("show");
}

function openModal2() {
    $("#openScanModal").modal("show");
    $("#graphDetailModal").modal("hide");
    scanner.start();
}

function drawColor(score) {
    if (score >= 80) {
		$("#lblTotalScore").after("<h4 class='col-md-12 col-sm-12 col-xs-12'>OK</h4>");
		$(".tdTotalScore").append("<h4 class='col-md-12 col-sm-12 col-xs-12'>OK</h4>");

    }
    else if (score >= 60 && score < 80) {
        $("#lblTotalScore").after("<h4 class='col-md-12 col-sm-12 col-xs-12'>Warning</h4>");
        $(".tdTotalScore").append("<h4 class='col-md-12 col-sm-12 col-xs-12'>Warning</h4>");
    }
    else if (score < 60) {
		$("#lblTotalScore").after("<h4 class='col-md-12 col-sm-12 col-xs-12'>Critical</h4>");
		$(".tdTotalScore").append("<h4 class='col-md-12 col-sm-12 col-xs-12'>Critical</h4>");
	}
}


$(document).ready(function () {
    ko.utils.arrayForEach(SCEModel.SCEList(), function (equipment) {
        chartID = equipment.chartId();
        ctx1 = document.getElementById(chartID);
        new Chart(ctx1, {
            type: 'doughnut',
            data: {
                labels: ['SECE Score', 'Total Score'],
                datasets: [{
					data: [equipment.totalPart(), equipment.totalSCE() - equipment.totalPart()],
					backgroundColor: [
						'#ebe050',
                        '#ffebee'
                    ],
					borderColor: [
						'#ebe050',
						'#ffebee'
                    ],
                    borderWidth: 1
                }]
            },
            options: {
                legend: {
                    display: false
                },
                cutoutPercentage: 80,
                tooltips: {
                    callbacks: {
                        label: function (tooltipItem, data) {
                            var dataset = data.datasets[tooltipItem.datasetIndex];
                            var meta = dataset._meta[Object.keys(dataset._meta)[0]];
                            var total = meta.total;
                            var currentValue = dataset.data[tooltipItem.index];
                            var percentage = parseFloat((currentValue / total * 100).toFixed(1));
                            return currentValue + ' (' + percentage + '%)';
                        },
                        title: function (tooltipItem, data) {
                            return data.labels[tooltipItem[0].index];
                        }
                    }
                }
            },
            centerText: {
                display: true,
                text: "Score",
                subText: equipment.totalPart() + " of " + equipment.totalSCE()
            }
        });

    });



});