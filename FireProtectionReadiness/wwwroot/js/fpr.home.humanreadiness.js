var chartData;
var urlPath = window.location.origin;


$("#print").on("click", function () {
	window.print();
});

function ViewModel() {
	var urlPath = window.location.origin;

	function FireHumanList(id, nip, name, position, phoneNumber, isAvailable, remark, modifiedDate, modifiedBy) {
		var self = this;
		self.id = ko.observable(id);
		self.nip = ko.observable(nip);
		self.name = ko.observable(name);
		self.position = ko.observable(position);
		self.phoneNumber = ko.observable(phoneNumber);
		self.isAvailable = ko.observable(isAvailable);
		self.remark = ko.observable(remark);
		self.modifiedDate = ko.observable(modifiedDate);
		self.modifiedBy = ko.observable(modifiedBy);
		self.isEdit = ko.observable(false);
		self.fireman = ko.observable("Fireman");
	}

	function HumanReadinessLevel(id, level, threshold, colorMain, colorSub) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.level = ko.observable(level);
		self.threshold = ko.observable(threshold);
		self.colorMain = ko.observable(colorMain);
		self.colorSub = ko.observable(colorSub);
	}

	var self = this;
	self.list = ko.observableArray([]);
	self.readinessList = ko.observableArray([]);

	self.getData = function () {
		$.ajax({
			url: "/api/human/getHumanReadiness/",
			type: "GET",
			async: false,
			success: function (data) {
				self.list([]);
				self.list(ko.utils.arrayMap(data, function (l) {
					return new FireHumanList(l.Id, l.NIP, l.Name, l.Position, l.PhoneNumber, l.IsAvailable, l.Remark, moment(new Date(l.ModifiedDate)).format("YYYY-MM-DD"), l.ModifiedBy)
				}));

			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});

		$.ajax({
			url: urlPath + "/api/masterSetting/GetHumanReadinessLevel/",
			type: "GET",
			async: false,
			success: function (data) {

				self.readinessList(ko.utils.arrayMap(data, function (h) {
					return new HumanReadinessLevel(h.Id, h.Level, h.Threshold, h.ColorMain, h.ColorSub);
				}));

			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}
	self.getData();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('viewModel'));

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
	let fontSize = (height / 140).toFixed(2);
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

$(document).ready(function () {
	$(".confirmEditButton").hide();
	$(".cancelEditButton").hide();
	var chart = document.getElementById('totalChart');
	if (chart !== null) {
		var avail = 0
		var unavail = 0;
		var mainCol = [];
		ko.utils.arrayForEach(viewModel.list(), function (list) {
			if (list.isAvailable())
				avail += 1;
			else
				unavail += 1;
		});
		ko.utils.arrayForEach(viewModel.readinessList(), function (list) {
			if (list.threshold() >= avail) {
				mainCol = [];
				mainCol.push(list.colorMain());
				mainCol.push(list.colorSub());
			}
		});
		new Chart(chart, {
			type: 'doughnut',
			data: {
				labels: ['Available Human', 'Unavailable Human'],
				datasets: [{
					label: '# of Human',
					data: [avail, unavail],
					backgroundColor: mainCol,
					borderColor: mainCol,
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
				text: "Available Human",
				subText: avail + " of " + (avail + unavail)
			}
		});
	}

	$('#tblHumanReadiness').DataTable({
		initComplete: function () {
			this.api().columns([0, 1, 2, 3, 4, 5, 6,7,8]).every(function (i) {
				var column = this;
				//var select = $('<select><option value=""></option></select>')
				//	.appendTo($(column.header()).empty())
				//	.on('change', function () {
				//		var val = $.fn.dataTable.util.escapeRegex(
				//			$(this).val()
				//		);

				//		column
				//			.search(val ? '^' + val + '$' : '', true, false)
				//			.draw();
				//	});

				//column.data().unique().sort().each(function (d) {
				//	t = d;
				//	select.append('<option value="' + t.replace(/(<([^>]+)>)/ig, "") + '">' + t + '</option>');
				//});
			});
		},
		"ordering": true,
		"scrollY": "450px",
		"scrollCollapse": true
	});

	$('#dashboardHumanTable').DataTable({
		initComplete: function () {
			this.api().columns([0, 1, 2, 3, 4]).every(function (i) {
				var column = this;
				var select = $('<select><option value=""></option></select>')
					.appendTo($(column.header()).empty())
					.on('change', function () {
						var val = $.fn.dataTable.util.escapeRegex(
							$(this).val()
						);

						column
							.search(val ? '^' + val + '$' : '', true, false)
							.draw();
					});

				column.data().unique().sort().each(function (d) {
					t = d;
					select.append('<option value="' + t.replace(/(<([^>]+)>)/ig, "") + '">' + t + '</option>');
				});
			});
		},
		"ordering": false
	});


	function showEdit($row) {
		$row.find('.editDataButton').hide();
		$row.find('.deleteDataButton').hide();
		$row.find('.confirmEditButton').show();
		$row.find('.cancelEditButton').show();
	}

	function hideEdit($row) {
		$row.find('.editDataButton').show();
		$row.find('.deleteDataButton').show();
		$row.find('.confirmEditButton').hide();
		$row.find('.cancelEditButton').hide();

		var inputName = $("#inputName").val().trim();
		var inputNip = $("#inputNip").val().trim();
		var inputRemark = $("#inputRemark").val().trim();
		var inputPhoneNumber = $("#inputPhoneNumber").val().trim();

		var textAvail = $row.find("td:nth-child(6) option:selected").text();

		$row.find("input").remove();
		$row.find("select").remove();
		$row.find("td:nth-child(2)").append(inputNip);
		$row.find("td:nth-child(3)").append(inputName);
		$row.find("td:nth-child(5)").append(inputPhoneNumber);
		$row.find("td:nth-child(6)").append(textAvail);
		$row.find("td:nth-child(7)").append(inputRemark);
	}

	$("#tblHumanReadiness").on('mousedown.edit', "span.btn.btn-primary.editDataButton", function (e) {
		var $row = $(this).closest("tr").off("mousedown");
		showEdit($row);
		var $inputNip = $row.find("td:nth-child(2)");
		var textNip = $inputNip.text().trim();
		$inputNip.html("").append("<input id='inputNip' type='text' value=\"" + textNip + "\">");

		var $inputName = $row.find("td:nth-child(3)");
		var textName = $inputName.text().trim();
		$inputName.html("").append("<input id='inputName' type='text' value=\"" + textName + "\">");

		var $inputPhoneNumber = $row.find("td:nth-child(5)");
		var textName = $inputPhoneNumber.text().trim();
		$inputPhoneNumber.html("").append("<input id='inputPhoneNumber' type='text' value=\"" + textName + "\">");

		var $selectAvail = $row.find("td:nth-child(6)");
		$selectAvail.html("").append('<select><option value="true">Available</option><option value="false">Not Available</option></select>');

		var $inputRemark = $row.find("td:nth-child(7)");
		var textRemark = $inputRemark.text().trim();
		$inputRemark.html("").append("<input id='inputRemark' type='text' value=\"" + textRemark + "\">");
	});

	$("#tblHumanReadiness").on('mousedown.edit', "span.btn.btn-danger.cancelEditButton", function (e) {
		var $row = $(this).closest("tr").off("mousedown");
		hideEdit($row);
	});


	$("#tblHumanReadiness").on('mousedown.save', "span.btn.btn-success.confirmEditButton", function (e) {
		var $row = $(this).closest("tr").off("mousedown");;
		var id = $row.find("td:first").text().trim();
		var inputNip = $("#inputNip").val().trim();
		var inputName = $("#inputName").val().trim();
		var inputPhoneNumber = $("#inputPhoneNumber").val().trim();
		var selectAvail = $row.find("td:nth-child(6) option:selected").val();
		var inputRemark = $("#inputRemark").val().trim();

		var data = JSON.stringify({
			Id: id,
			NIP: inputNip,
			Name: inputName,
			Position: "1",	//Fireman position
			phoneNumber: inputPhoneNumber,
			IsAvailable: selectAvail,
			Remark: inputRemark
		});

		$.ajax({
			url: urlPath + '/api/Human/UpdateHumanReadiness/',
			contentType: "application/json; charset=utf-8",
			data: data,
			type: 'POST',
			dataType: "json",
			success: function (result) {
				hideEdit($row);
				location.reload();
			},
			error: function (xhr) {
				console.log(xhr.responseText);
			}
		});

	});

	$("#tblHumanReadiness").on("mousedown", "span.btn.btn-danger.deleteDataButton", function (e) {
		var table = $('#tblHumanReadiness').DataTable();
		var $row = $(this).closest("tr");
		var id = $row.find("td:first").text().trim();

		if (window.confirm('Are you sure you want Delete ?')) {
			$.ajax({
				url: urlPath + '/api/Human/DeleteHumanReadiness/' + id,
				type: 'POST',
				success: function () {
					console.log("Delete Success");
					$row.remove();

					viewModel.list.remove(function (item) {
						return item.id() == id;
					});

					location.reload();
				},
				error: function (xhr) {
					console.log(xhr.responseText);
				}
			});
		} else {
			console.log('cancel');
		}

	})


});
