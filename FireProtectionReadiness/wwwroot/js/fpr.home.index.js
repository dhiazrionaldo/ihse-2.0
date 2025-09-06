var charLabel = [], charData = [], charWeight = [], dataRadar = [], viewModel;

function ViewModel() {
	var urlPath = window.location.origin;

	function Equipment(tagNumber, categoryName, equipmentName, percentage, validateAt, validateBy) {
		var self = this;
		self.tagNumber = ko.observable(tagNumber);
		self.categoryName = ko.observable(categoryName);
		self.equipmentName = ko.observable(equipmentName);
		self.validateAt = ko.observable(validateAt);
		self.percentage = ko.observable(percentage);
		self.validateBy = ko.observable(validateBy);
		self.url = ko.observable("/Home/HistoryEquipment?tagNumber=" + tagNumber);
	}

	function Summary(color, count, total) {
		var self = this;
		self.colorMain = ko.observable(color);
		self.count = ko.observable(count);
		self.total = ko.observable(total);
	}

	var self = this;
	self.list = ko.observableArray([]);
	self.sumList = ko.observableArray([]);

	self.getData = function () {
		$.ajax({
			url: "/api/FireEquipment/GetTotalInfoEquipment/",
			type: "GET",
			async: false,
			success: function (data) {
				self.list([]);
				var red = 0, yellow = 0, green = 0, total = 0;

				self.list(ko.utils.arrayMap(data, function (l) {
					if (l.Percentage >= 80) {
						if (l.ValidateAt == null) {
							green++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "green", " ", l.ValidateBy);
						} else {
							green++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "green", moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
						}

					}
					else if ((l.Percentage >= 60) & (l.Percentage < 80)) {
						if (l.ValidateAt == null) {
							yellow++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "yellow", " ", l.ValidateBy);
						} else {
							yellow++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "yellow", moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
						}

					}
					else if (l.Percentage < 60) {
						if (l.ValidateAt == null) {
							red++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "red", " ", l.ValidateBy);
						} else {
							red++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "red", moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
						}

					}
				}));

				self.sumList.push(new Summary('#43a047', green, total));
				self.sumList.push(new Summary('#fdd835', yellow, total));
				self.sumList.push(new Summary('#d32f2f', red, total));
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}

	self.getData();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('dashboardEquipment'));

function getChartData() {
	$.ajax({
		type: 'GET',
		url: '/api/FireEquipment/getChartEquipment',
		async: false,
		success: function (data) {
			data.forEach(function (d) {
				charLabel.push(d.CategoryName);
				charData.push(d.Score);
				charWeight.push(d.Weight);
			});
		}
	});
}

getChartData();

$(document).ready(function () {
	//var isPrint = false;
	Chart.defaults.global.defaultFontSize = 8;
	if (screen.width < 1126) {
		Chart.defaults.global.defaultFontSize = 6;
	}
	var ctx1 = document.getElementById('totalChartRadar');
	var ctx2 = document.getElementById('totalChartDough');
	ctx1.onclick = function (evt) {
		window.location.href = "/Home/HistoryEquipment";
	}
	var myChart1 = new Chart(ctx1, {
		type: 'radar',
		data: {
			labels: charLabel,//['A', 'B', 'C', 'D', 'E', 'F'],
			datasets: [{
				backgroundColor: 'rgba(244, 67, 54, 0.3)',
				borderColor: 'rgba(244, 67, 54, 1.0)',
				pointBackgroundColor: 'rgba(244, 67, 54, 1.0)',
				pointBorderColor: 'white',
				data: charData,//[20, 10, 4, 2, 12, 19],
			}]

		},
		options: {
			//aspectRatio: 1,
			scale: {
				pointLabels: {
					display: true,
					fontSize: 200,
					fontColor: "black"
				},
				gridLines: {
					color: "black",
					lineWidth: 2
				},
				ticks: {
					display: false,
					maxTicksLimit: 1,
					min: 0,
					max: 100
				}
			},
			tooltips: {
				callbacks: {
					label: function (tooltipItem, data) {
						var dataset = data.datasets[tooltipItem.datasetIndex];
						var currentValue = dataset.data[tooltipItem.index];
						return 'Score: ' + Math.round(currentValue) + ' %';
					},
					title: function (tooltipItem, data) {
						return data.labels[tooltipItem[0].index];
					}
				}
			}
		},
		centerText: {
			display: false,
			text: "Score",
			subText: ""
		}
	});


	var ctx2 = document.getElementById('totalChartDough');
	ctx2.onclick = function (evt) {
		window.location.href = "/Home/HistoryEquipment";
	}

	var doughScore = 0
	var totalWeight = 0;
	var totalScore = 0;
	var dataLen = charData.length;

	for (i = 0; i < dataLen; i++) {
		totalWeight += charWeight[i];
	}

	for (i = 0; i < dataLen; i++) {
		totalScore += ((charData[i] * charWeight[i]) / totalWeight);
	}

	doughScore = totalScore;
	notDoughScore = totalWeight - doughScore;

	var myChart2 = new Chart(ctx2, {
		type: 'doughnut',
		data: {
			labels: ['Total Score', 'NG'],
			datasets: [{
				data: [doughScore, notDoughScore],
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
			cutoutPercentage: 80,
			tooltips: {
				callbacks: {
					label: function (tooltipItem, data) {
						if (data.labels[tooltipItem.index] == "NG")
							return "";
						else {
							var dataset = data.datasets[tooltipItem.datasetIndex];
							var meta = dataset._meta[Object.keys(dataset._meta)[0]];
							var total = meta.total;
							var currentValue = dataset.data[tooltipItem.index];
							var percentage = parseFloat((currentValue / total * 100).toFixed(2));
							return percentage + " %";

						}
					},
					title: function (tooltipItem, data) {
						if (data.labels[tooltipItem[0].index] == "NG")
							return "";
						else {
							return data.labels[tooltipItem[0].index];
						}
					}
				}
			}
		},
		centerText: {
			display: true,
			text: "Fire Equipment",
			subText: parseFloat((doughScore / (doughScore + notDoughScore) * 100).toFixed(2)) + " % Score"
		}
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
		// console.log(ctx.canvas);

		ctx.restore();
		let fontSize = (height / 150).toFixed(2);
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


	$("#print").on("click", function () {
		var css = '@page { size: landscape; size: A3; }',
			head = document.head || document.getElementsByTagName('head')[0],
			style = document.createElement('style');

		style.type = 'text/css';
		style.media = 'print';

		if (style.styleSheet) {
			style.styleSheet.cssText = css;
		} else {
			style.appendChild(document.createTextNode(css));
		}

		head.appendChild(style);

		window.print();
	});

	$('#equipmentDashboardTable').DataTable({
		//initComplete: function () {
		//this.api().columns([0, 1, 2, 3, 4, 5]).every(function (i) {
		//	var column = this;
		//		var select = $('<select><option value=""></option></select>')
		//			.appendTo($(column.header()).empty())
		//			.on('change', function () {
		//				var val = $.fn.dataTable.util.escapeRegex(
		//					$(this).val()
		//				);

		//				column
		//					.search(val ? '^' + val + '$' : '', true, false)
		//					.draw();
		//			});

		//		column.data().unique().sort().each(function (d) {
		//			t = d;
		//			select.append('<option value="' + t.replace(/(<([^>]+)>)/ig, "") + '">' + t + '</option>');
		//		});
		//	});
		//},
		"ordering": true,
		"order": [[4, 'desc']]
	});

});