//var charLabel = [], charData = [], charWeight = [], dataRadar = [], viewModel;

//function ViewModel() {
//	var urlPath = window.location.origin;

//	function Equipment(tagNumber, categoryName, equipmentName, percentage, modifiedDate, modifiedBy, validateAt, validateBy) {
//		var self = this;
//		self.tagNumber = ko.observable(tagNumber);
//		self.categoryName = ko.observable(categoryName);
//		self.equipmentName = ko.observable(equipmentName);
//		self.modifiedDate = ko.observable(modifiedDate);
//		self.percentage = ko.observable(percentage);
//		self.modifiedBy = ko.observable(modifiedBy);
//		self.validateAt = ko.observable(validateAt);
//		self.validateBy = ko.observable(validateBy);
//		self.url = ko.observable("/Home/HistoryEquipment?tagNumber=" + tagNumber);
//	}

//	function Summary(color, count) {
//		var self = this;
//		self.colorMain = ko.observable(color);
//		self.count = ko.observable(count);
//	}

//	var self = this;
//	self.list = ko.observableArray([]);
//	self.sumList = ko.observableArray([]);

//	self.getData = function () {
//		$.ajax({
//			url: "/api/FireEquipment/GetTotalInfoEquipmentValidation/",
//			type: "GET",
//			async: false,
//			success: function (data) {
//				self.list([]);
//				var red = 0, yellow = 0, green = 0;

//				self.list(ko.utils.arrayMap(data, function (l) {
//					if (l.Percentage >= 80) {
//						green++;
//						return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "green", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
//					}
//					else if ((l.Percentage >= 60) & (l.Percentage < 80)) {
//						yellow++;
//						return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "yellow", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
//					}
//					else if (l.Percentage < 60) {
//						red++;
//						return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "red", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
//					}
//				}));

//				self.sumList.push(new Summary('#43a047', green));
//				self.sumList.push(new Summary('#fdd835', yellow));
//				self.sumList.push(new Summary('#d32f2f', red));

//				console.log(data);
//			},
//			error: function (xhr) {
//				alert(xhr.responseText);
//			}
//		});
//	}

//	self.getData();
//}

//viewModel = new ViewModel();
//ko.applyBindings(viewModel, document.getElementById('dashboardEquipment'));

//function getChartData() {
//	$.ajax({
//		type: 'GET',
//		url: '/api/FireEquipment/getChartEquipment',
//		async: false,
//		success: function (data) {
//			data.forEach(function (d) {
//				charLabel.push(d.CategoryName);
//				charData.push(d.Score);
//				charWeight.push(d.Weight);
//			});
//		}
//	});
//}

//getChartData();

//$(document).ready(function () {
//	//var isPrint = false;
//	Chart.defaults.global.defaultFontSize = 8;
//	if (screen.width < 1126) {
//		Chart.defaults.global.defaultFontSize = 6;
//	}
//	//var ctx1 = document.getElementById('totalChartRadar');
//	//var ctx2 = document.getElementById('totalChartDough');
//	//ctx1.onclick = function (evt) {
//	//	window.location.href = "/Home/HistoryEquipment";
//	//}
//	//var myChart1 = new Chart(ctx1, {
//	//	type: 'radar',
//	//	data: {
//	//		labels: charLabel,//['A', 'B', 'C', 'D', 'E', 'F'],
//	//		datasets: [{
//	//			backgroundColor: 'rgba(244, 67, 54, 0.3)',
//	//			borderColor: 'rgba(244, 67, 54, 1.0)',
//	//			pointBackgroundColor: 'rgba(244, 67, 54, 1.0)',
//	//			pointBorderColor: 'white',
//	//			data: charData,//[20, 10, 4, 2, 12, 19],
//	//		}]

//	//	},
//	//	options: {
//	//		//aspectRatio: 1,
//	//		scale: {
//	//			pointLabels: {
//	//				display: true,
//	//				fontSize: 200,
//	//				fontColor: "black"
//	//			},
//	//			gridLines: {
//	//				color: "black",
//	//				lineWidth: 2
//	//			},
//	//			ticks: {
//	//				display: false,
//	//				maxTicksLimit: 1,
//	//				min: 0,
//	//				max: 100
//	//			}
//	//		},
//	//		tooltips: {
//	//			callbacks: {
//	//				label: function (tooltipItem, data) {
//	//					var dataset = data.datasets[tooltipItem.datasetIndex];
//	//					var currentValue = dataset.data[tooltipItem.index];
//	//					return 'Score: ' + Math.round(currentValue) + ' %';
//	//				},
//	//				title: function (tooltipItem, data) {
//	//					return data.labels[tooltipItem[0].index];
//	//				}
//	//			}
//	//		}
//	//	},
//	//	centerText: {
//	//		display: false,
//	//		text: "Score",
//	//		subText: ""
//	//	}
//	//});


//	var ctx2 = document.getElementById('totalChartDough');
//	ctx2.onclick = function (evt) {
//		window.location.href = "/Home/HistoryEquipment";
//	}

//	var doughScore = 0
//	var totalWeight = 0;
//	var totalScore = 0;
//	var dataLen = charData.length;

//	for (i = 0; i < dataLen; i++) {
//		totalWeight += charWeight[i];
//	}

//	for (i = 0; i < dataLen; i++) {
//		totalScore += ((charData[i] * charWeight[i]) / totalWeight);
//	}

//	doughScore = totalScore;
//	notDoughScore = totalWeight - doughScore;

//	var myChart2 = new Chart(ctx2, {
//		type: 'doughnut',
//		data: {
//			labels: ['Total Score', 'NG'],
//			datasets: [{
//				data: [doughScore, notDoughScore],
//				backgroundColor: [
//					'#e53935',
//					'#ffebee'
//				],
//				borderColor: [
//					'#e53935',
//					'#ffebee'
//				],
//				borderWidth: 1
//			}]
//		},
//		options: {
//			cutoutPercentage: 80,
//			tooltips: {
//				callbacks: {
//					label: function (tooltipItem, data) {
//						if (data.labels[tooltipItem.index] == "NG")
//							return "";
//						else {
//							var dataset = data.datasets[tooltipItem.datasetIndex];
//							var meta = dataset._meta[Object.keys(dataset._meta)[0]];
//							var total = meta.total;
//							var currentValue = dataset.data[tooltipItem.index];
//							var percentage = parseFloat((currentValue / total * 100).toFixed(2));
//							return percentage + " %";

//						}
//					},
//					title: function (tooltipItem, data) {
//						if (data.labels[tooltipItem[0].index] == "NG")
//							return "";
//						else {
//							return data.labels[tooltipItem[0].index];
//						}
//					}
//				}
//			}
//		},
//		centerText: {
//			display: true,
//			text: "Fire Equipment",
//			subText: parseFloat((doughScore / (doughScore + notDoughScore) * 100).toFixed(2)) + " % Score"
//		}
//	});

//	Chart.pluginService.register({
//		beforeDraw: function (chart) {
//			if (chart.config.centerText.display !== null &&
//				typeof chart.config.centerText.display !== 'undefined' &&
//				chart.config.centerText.display) {
//				drawTotals(chart);
//			}
//		}
//	});

//	function drawTotals(chart) {

//		let width = chart.chart.width;
//		let height = chart.chart.height;
//		let ctx = chart.chart.ctx;
//		// console.log(ctx.canvas);

//		ctx.restore();
//		let fontSize = (height / 150).toFixed(2);
//		ctx.font = fontSize + "em sans-serif";
//		ctx.fillStyle = "rgba(25,25,25,1)";
//		ctx.textBaseline = "middle";

//		let text = chart.config.centerText.text;
//		let textX = Math.round((width - ctx.measureText(text).width) * 0.5);
//		let textY = height / 2;
//		let subText = chart.config.centerText.subText;
//		let subTextX = Math.round((width - ctx.measureText(subText).width) * 0.5);
//		let subTextY = (height / 1.5);
//		ctx.fillText(text, textX, textY);
//		ctx.fillText(subText, subTextX, subTextY);
//		ctx.save();

//	}

//	$("#validate").on("click", function () {
//		$.ajax({
//			type: 'POST',
//			url: '/api/FireEquipment/Validate',
//			async: false,
//			success: function (data) {
//				alert("Success");
//				window.location.reload();
//			}
//		});

//	});


//	$("#print").on("click", function () {
//		var css = '@page { size: landscape; size: A3; }',
//			head = document.head || document.getElementsByTagName('head')[0],
//			style = document.createElement('style');

//		style.type = 'text/css';
//		style.media = 'print';

//		if (style.styleSheet) {
//			style.styleSheet.cssText = css;
//		} else {
//			style.appendChild(document.createTextNode(css));
//		}

//		head.appendChild(style);

//		window.print();
//	});

//	$('#equipmentDashboardTable').DataTable({
//		//initComplete: function () {
//		//	this.api().columns([0, 1, 2, 3, 4, 5, 6, 7]).every(function (i) {
//		//		var column = this;
//		//		var select = $('<select><option value=""></option></select>')
//		//			.appendTo($(column.header()).empty())
//		//			.on('change', function () {
//		//				var val = $.fn.dataTable.util.escapeRegex(
//		//					$(this).val()
//		//				);

//		//				column
//		//					.search(val ? '^' + val + '$' : '', true, false)
//		//					.draw();
//		//			});

//		//		column.data().unique().sort().each(function (d) {
//		//			t = d;
//		//			select.append('<option value="' + t.replace(/(<([^>]+)>)/ig, "") + '">' + t + '</option>');
//		//		});
//		//	});
//		//},
//		"ordering": false,
//		"bLengthChange": false,
//		"searching": false,
//		scrollX: true,
//		"ordering": true,
//		"order": [[6, 'desc']]
//	});

//});
var charLabel = [], charData = [], charWeight = [], dataRadar = [], viewModel;

//var dataTableInstance; // Define the dataTableInstance variable
function ViewModel() {
	var urlPath = window.location.origin;

	function Equipment(tagNumber, categoryName, equipmentName, percentage, modifiedDate, modifiedBy, validateAt, validateBy) {
		var self = this;
		self.tagNumber = ko.observable(tagNumber);
		self.categoryName = ko.observable(categoryName);
		self.equipmentName = ko.observable(equipmentName);
		self.modifiedDate = ko.observable(modifiedDate);
		self.percentage = ko.observable(percentage);
		self.modifiedBy = ko.observable(modifiedBy);
		self.validateAt = ko.observable(validateAt);
		self.validateBy = ko.observable(validateBy);
		self.url = ko.observable("/Home/HistoryEquipment?tagNumber=" + tagNumber);
	}

	function SummaryIncident(terminal, inProgress, closed, total) {
		var self = this;
		self.terminal = ko.observable(terminal);
		self.inProgress = ko.observable(inProgress);
		self.closed = ko.observable(closed);
		self.total = ko.observable(total);
	}

	function SummaryEquipmentDamage(terminal, inProgress, closed, total) {
		var self = this;
		self.terminal = ko.observable(terminal);
		self.inProgress = ko.observable(inProgress);
		self.closed = ko.observable(closed);
		self.total = ko.observable(total);
	}

	function SummaryUnsafeActCondition(terminal, inProgress, closed, total) {
		var self = this;
		self.terminal = ko.observable(terminal);
		self.inProgress = ko.observable(inProgress);
		self.closed = ko.observable(closed);
		self.total = ko.observable(total);
	}

	function Summary(color, colorSub, count, total) {
		var self = this;
		self.colorMain = ko.observable(color);
		self.colorSub = ko.observable(colorSub);
		self.count = ko.observable(count);
		self.total = ko.observable(total);
	}

	var self = this;
	self.list = ko.observableArray([]);
	self.sumList = ko.observableArray([]);
	self.summaryIncident = ko.observableArray([]);
	self.summaryEquipmentDamage = ko.observableArray([]);
	self.summaryUnsafeActCondition = ko.observableArray([]);


	//function getPercentageRangeByColor(color) {
	//	// Define a mapping of colors to percentage ranges
	//	var colorRanges = {
	//		'red': { min: 0, max: 60 },
	//		'yellow': { min: 60, max: 80 },
	//		'green': { min: 80, max: 100 }
	//	};

	//	// Return the percentage range for the provided color
	//	return colorRanges[color] || { min: 0, max: 100 };
	//}

	//self.filterByColor = function (color) {
	//	// Get the percentage range for the provided color
	//	var percentageRange = getPercentageRangeByColor(color);

	//	// Filter the data based on the percentage range
	//	var filteredData = ko.utils.arrayFilter(self.list(), function (item) {
	//		var percentageValue = parseInt(item.percentage());
	//		return percentageValue >= percentageRange.min && percentageValue < percentageRange.max;
	//	});

	//	// Clear the current list to repopulate it with filtered data
	//	self.list([]);

	//	// Add the filtered data back to the list
	//	self.list(filteredData);

	//};

	self.getSummaryIncident = function () {
		$.ajax({
			url: "/api/FireEquipment/GetSummaryIncident/",
			type: "GET",
			async: false,
			success: function (data) {
				self.summaryIncident([]);

				self.summaryIncident(ko.utils.arrayMap(data, function (l) {
					return new SummaryIncident(l.Terminal, l.InProgress, l.Closed, l.Total)
				}));
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}

	self.getSummaryEquipmentDamage = function () {
		$.ajax({
			url: "/api/FireEquipment/GetEquipmentDamageSummary/",
			type: "GET",
			async: false,
			success: function (data) {
				self.summaryEquipmentDamage([]);

				self.summaryEquipmentDamage(ko.utils.arrayMap(data, function (l) {
					return new SummaryEquipmentDamage(l.Terminal, l.InProgress, l.Closed, l.Total)
				}));
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}

	self.getSummaryUnsafeActCondition = function () {
		$.ajax({
			url: "/api/FireEquipment/GetUnsafeActConditionSummary/",
			type: "GET",
			async: false,
			success: function (data) {
				self.summaryUnsafeActCondition([]);

				self.summaryUnsafeActCondition(ko.utils.arrayMap(data, function (l) {
					return new SummaryUnsafeActCondition(l.Terminal, l.InProgress, l.Closed, l.Total)
				}));
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}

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
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "green", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, " ", l.ValidateBy);
						} else {
							green++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "green", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
						}
					}
					else if ((l.Percentage >= 60) & (l.Percentage < 80)) {
						if (l.ValidateAt == null) {
							yellow++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "yellow", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, " ", l.ValidateBy);
						} else {
							yellow++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "yellow", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
						}
					}
					else if (l.Percentage < 60) {
						if (l.ValidateAt == null) {
							red++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "red", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, " ", l.ValidateBy);
						} else {
							red++;
							total++;
							return new Equipment(l.TagNumber, l.CategoryName, l.EquipmentName, "red", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy, moment(l.ValidateAt).format("DD MMM YYYY"), l.ValidateBy);
						}
					}
				}));

				self.sumList.push(new Summary('#43a047', '#edffef', green, total));
				self.sumList.push(new Summary('#fdd835', '#fffaed', yellow, total));
				self.sumList.push(new Summary('#d32f2f', '#ffeded', red, total));
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}

	self.getData();
	self.getSummaryIncident();
	self.getSummaryEquipmentDamage();
	self.getSummaryUnsafeActCondition();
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

	var barChartData = {
		labels: charLabel,//['A', 'B', 'C', 'D', 'E', 'F'],
		datasets: [{
			backgroundColor: 'rgba(244, 67, 54, 0.3)',
			borderColor: 'rgba(244, 67, 54, 1.0)',
			pointBackgroundColor: 'rgba(244, 67, 54, 1.0)',
			pointBorderColor: 'white',
			data: charData, //[20, 10, 4, 2, 12, 19],
		}]

	};
	var barChartOption = {
		scales: {
			yAxes: [{
				ticks: {
					beginAtZero: true
				}
			}]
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
	};
	var myChart1 = new Chart.Bar(ctx1, {
		data: barChartData,
		options: barChartOption,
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
	notDoughScore = 100 - doughScore;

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
							/*var percentage = parseFloat((currentValue / total * 100).toFixed(2));*/
							var percentage = parseFloat(doughScore.toFixed(2));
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
			/*subText: parseFloat((doughScore / (doughScore + notDoughScore) * 100).toFixed(2)) + " % Score"*/
			subText: parseFloat(doughScore.toFixed(2)) + " % Score"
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

	$.fn.dataTable.ext.sErrMode = 'none';
	var dt = $('#equipmentDashboardTable').DataTable({
		"ordering": true,
		"order": [[4, 'desc']],
		suppressWarnings: true,
		scrollX: true,
		searchPanes: {
			columns: [3],
			dtOpts: {
				columnDefs: [
					{
						searchPanes: {
							options: [
								{ label: 'Green', value: 'green' },
								{ label: 'Yellow', value: 'yellow' },
								{ label: 'Red', value: 'red' }
							],
							label: 'Filter by Score',
							show: false
						},
						targets: 3 // Index of the "Total Score" column
					}
				]
			}
		},
		dom: 'Plfrtip',
		columnDefs: [
			{
				targets: 3, // Index of the "Total Score" column
				render: function (data, type, row, meta) {
					if (type === 'filter') {
						// Extract the color value from the HTML markup using a regular expression
						var colorMatch = /background-color: ([a-z]+)/.exec(data);
						if (colorMatch && colorMatch.length > 1) {
							var colorValue = colorMatch[1];
							return colorValue;
						}
						return '';
					}
					// Display the original HTML for the table
					return data;
				}
			},
		]
	});

	dt.on('select.dt', () => {
		dt.searchPanes.rebuildPane(0, true);
	});

	dt.on('deselect.dt', () => {
		dt.searchPanes.rebuildPane(0, true);
	});

});