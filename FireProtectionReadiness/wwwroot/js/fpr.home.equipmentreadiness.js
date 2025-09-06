var equipmentModel;
var url = window.location.origin;
var ctx1;
var ChartID;
var selectEquipment = $('#selectEquipment');

function EquipmentModel() {
    var self;
    self = this;

	function Score(color, value) {
		var self;
		self = this;
		self.opText = ko.observable('●');
		self.color = ko.observable(color);
		self.value = ko.observable(value);
	}

    function EquipmentName(chartId, equipmentName, totalPart, totalEquipment, equipmentReady, totalEQList) {
        var self;
        self = this;
        self.chartId = ko.observable(chartId);
        self.equipmentName = ko.observable(equipmentName);
        self.totalPart = ko.observable(totalPart);
        self.totalEquipment = ko.observable(totalEquipment);
        self.equipmentReady = ko.observable(equipmentReady);
        self.totalEQList = ko.observable(totalEQList);
    }

    function EquipmentDetail(id, equipmentCode, equipmentName, weight, createdDate, tagNumber) {
        var self;
        self = this;
        self.id = ko.observable(id);
        self.equipmentCode = ko.observable(equipmentCode);
        self.equipmentName = ko.observable(equipmentName);
        self.weight = ko.observable(weight);
        self.createdDate = ko.observable(createdDate);
        self.tagNumber = ko.observable(tagNumber);
        self.inspectionParts = ko.observableArray([]);
    }

    function NotReadyEquipmentList(eQDetailId, eQListId, equipmentName, tagNumber, totalWeight, totalScore, modifiedDate, modifiedBy) {
        var self;
        self = this;
        self.eQDetailId = ko.observable(eQDetailId);
        self.eQListId = ko.observable(eQListId);
        self.equipmentName = ko.observable(equipmentName);
        self.tagNumber = ko.observable(tagNumber);
        self.totalWeight = ko.observable(totalWeight);
        self.totalScore = ko.observable(totalScore);
        self.status = ko.observable((totalScore < 60 ? 'Critical' : (totalScore < 81 ? 'Warning' : 'OK')));
        self.modifiedDate = ko.observable(modifiedDate);
        self.modifiedBy = ko.observable(modifiedBy);
    }

    function InspectionEquipmentTable(id, eqlistId, partId, partName, weight, score, totalScore, isDaily, isWeekly, isMonthly, isYearly, remark, createdDate, createdBy, modifiedDate, modifiedBy, equipmentName, locationId, locationName, subLocation, tagNumber, fileName, contentType, size, data) {
        var self;
        self = this;
        self.id = ko.observable(id);
        self.eqlistId = ko.observable(eqlistId);
        self.partId = ko.observable(partId);
        self.partName = ko.observable(partName);
        self.weight = ko.observable(weight);
        self.score = ko.observable(score);
        self.totalScore = ko.observable(totalScore);
        self.isDaily = ko.observable(isDaily);
        self.isWeekly = ko.observable(isWeekly);
        self.isMonthly = ko.observable(isMonthly);
        self.isYearly = ko.observable(isYearly);
        self.remark = ko.observable(remark);
        self.createdDate = ko.observable(createdDate);
        self.createdBy = ko.observable(createdBy);
        self.modifiedDate = ko.observable(modifiedDate);
        self.modifiedBy = ko.observable(modifiedBy);
        self.equipmentName = ko.observable(equipmentName);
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

	var equipmentListId = 0;
    self.equipmentDetailList = ko.observableArray([]);
    self.notReadyEquipmentList = ko.observableArray([]);
    self.equipmentInfo = ko.observable();
    self.equipmentList = ko.observableArray([]);
    self.inspectionList = ko.observableArray([]);
    self.equipmentDescription = ko.observable(new EquipmentDetail(0, "asdd", "###", 0, moment(new Date()).format("YYYY-MM-DD"), "####"));
	self.parts = ko.observableArray([]);
	self.equipmentScore = ko.observableArray([new Score('#ff0000', 0), new Score('#ffff00', 50), new Score('#00ff00', 100)]);
    self.equipmentTemp = ko.observableArray([]);
    self.inspection = ko.observable("");

	self.setScore = function (option, item) {
		ko.applyBindingsToNode(option, { style: { color: item.color, 'font-size': '2em' } }, item);
	}

    self.getEquipmentList = function () {
        $.ajax({
            url: url + "/api/FireEquipment/GetFireEquipmentChart",
            type: "GET",
            //async: false,
            success: function (data) {
                self.equipmentList(ko.utils.arrayMap(data, function (equipment) {
                    return new EquipmentName(equipment.ChartID, equipment.EquipmentName, equipment.TotalPart, equipment.TotalEquipment, equipment.EquipmentReady, equipment.TotalEQList)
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

        self.equipmentDescription(new EquipmentDetail(0, "asdd", eqDesc.EquipmentName, 0, moment(new Date()).format("YYYY-MM-DD"), eqDesc.TagNumber));
        self.equipmentDescription().inspectionParts(ko.utils.arrayMap(parts, function (p) {
            return new InspectionEquipmentTable(p.Id, p.EqlistId, p.PartId, p.PartName, p.Weight, p.Score, p.TotalScore, p.IsDaily, p.IsWeekly, p.IsMonthly, p.IsYearly, p.Remark, moment(new Date()).format("YYYY-MM-DD"), "", moment(new Date()).format("YYYY-MM-DD"), "", "", 0, "", "", "", "", "", 0, "");
		}));
    }

	self.saveInspection = function () {

        var d = ko.toJSON(self.equipmentDescription());

        $.ajax({
            url: "/api/FireEquipment/SaveInspectionParts/",
            type: "POST",
            dataType: "json",
            contentType: "application/json",
            data: d,
            success: function (data) {
				alert("Success!!");
				self.getEquipmentDetailList(equipmentListId);
                closeModal3();
            },
            error: function (xhr) {
                console.log(xhr);
            }
        });
    }

	self.getEquipmentDetailList = function (eqListId) {
		$.ajax({
            url: url + "/api/FireEquipment/GetFireEquipmentByEquipmentListId/" + eqListId,
			type: "GET",
			success: function (data) {
				self.equipmentDetailList(ko.utils.arrayMap(data, function (equipmentList) {

					var formattedEquipmentDate = new Date(equipmentList.ModifiedDate);
					const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
					let formattedDate = formattedEquipmentDate.getDate() + "-" + months[formattedEquipmentDate.getMonth()] + "-" + formattedEquipmentDate.getFullYear();
                    return new InspectionEquipmentTable(0, equipmentList.EqlistId, equipmentList.PartId, "", 0, equipmentList.Score, equipmentList.TotalScore, equipmentList.IsDaily, equipmentList.IsWeekly, equipmentList.IsMonthly, equipmentList.IsYearly, "", equipmentList.CreatedDate, equipmentList.CreatedBy, formattedDate, equipmentList.ModifiedBy,
						equipmentList.EquipmentName, equipmentList.LocationID, equipmentList.LocationName, equipmentList.SubLocation, equipmentList.TagNumber, equipmentList.FileName, equipmentList.ContentType, equipmentList.Size, equipmentList.Data);
				}));
				self.equipmentInfo(self.equipmentDetailList()[self.equipmentDetailList().length - 1]);
				drawColor(data[(data.length - 1)].TotalScore);
				var qrcode = new QRCode("qrcode", { width: 100, height: 100} );
				qrcode.makeCode(self.equipmentInfo().tagNumber());

				var qrcode2 = new QRCode("qrcode2", { width: 100, height: 100 });
				qrcode2.makeCode(self.equipmentInfo().tagNumber());
			}
		});
    };

    self.deleteScore = function (item) {
        $.ajax({
            url: url + "/api/FireEquipment/deleteInspectionScore/" + item.eqlistId(),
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

    self.getNotReadyEquipment = function (partName) {
        self.notReadyEquipmentList([]);
        $.ajax({
            url: url + "/api/FireEquipment/GetNotReadyEquipmentListByName/" + partName,
            type: "GET",
            success: function (data) {
                
                self.notReadyEquipmentList(ko.utils.arrayMap(data, function (equipment) {
                    var formattedEquipmentDate = new Date(equipment.ModifiedDate);
                    const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                    let formattedDate = formattedEquipmentDate.getDate() + "-" + months[formattedEquipmentDate.getMonth()] + "-" + formattedEquipmentDate.getFullYear();

                    return new NotReadyEquipmentList(equipment.EQDetailId, equipment.EQListId, equipment.EquipmentName, equipment.TagNumber, equipment.TotalWeight, equipment.TotalScore, formattedDate /*equipment.ModifiedDate*/, equipment.ModifiedBy)
                }));
            }
        });
    }

    $("#selectEquipment").change(function () {
        equipmentListId = $(this).val();
        
        self.getEquipmentDetailList(equipmentListId);
    });

	$(document).on("click", ".modalDialog", function () {
		self.equipmentDetailList([]);
        var partName = $(this).data('part');
        $.ajax({
            url: url + "/api/FireEquipment/GetEquipmentListByNameForDropdown/" + partName,
            type: "GET",
            success: function (data) {
                selectEquipment.empty();
                selectEquipment.append($("<option></option>").val('').html('Select Equipment'));
                $.each(data, function (i, equipment) {
                    selectEquipment.append($("<option></option>").val(equipment.Id).html(equipment.EquipmentName));
                });
            }
        });

        self.getNotReadyEquipment(partName);
    });

    self.getEquipmentList();
}

equipmentModel = new EquipmentModel();
ko.applyBindings(equipmentModel, document.getElementById('equipment'));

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
        url: url + "/api/FireEquipment/GetFireEquipmentParts/" + tagNumber + "/" + equipmentModel.inspection(),
        type: "GET",
        //async: false,
        success: function (data) {
            if (data.m_Item1) {
                equipmentModel.mapParts(data);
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
    ko.utils.arrayForEach(equipmentModel.equipmentList(), function (equipment) {
        chartID = equipment.chartId();
        ctx1 = document.getElementById(chartID);
        new Chart(ctx1, {
            type: 'doughnut',
            data: {
                labels: ['Equipment Score', 'Total Score'],
                datasets: [{
					data: [equipment.totalPart(), equipment.totalEquipment() - equipment.totalPart()],
					backgroundColor: [
						'#e53935',
                        '#ffebee'
                    ],
					borderColor: [
						'#e53935',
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
                subText: equipment.totalPart() + " of " + equipment.totalEquipment()
            }
        });

    });



});