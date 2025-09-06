var charLabel = [], charData = [], charWeight = [], dataRadar = [], viewModel, dt;

function ViewModel() {
	var self = this;
	var urlPath = window.location.origin;
	self.searchLocationId = ko.observable(0);
	self.locationList = [];
	self.greenSummary = new Summary('#43a047', '#edffef', 0, 0);
	self.yellowSummary = new Summary('#fdd835', '#fffaed', 0, 0);
	self.redSummary = new Summary('#d32f2f', '#ffeded', 0, 0);



	function SCE(tagNumber, categoryName, SCEName, percentage, modifiedDate, modifiedBy) {
		var self = this;
		self.tagNumber = ko.observable(tagNumber);
		self.categoryName = ko.observable(categoryName);
		self.SCEName = ko.observable(SCEName);
		self.percentage = ko.observable(percentage);
		self.modifiedDate = ko.observable(modifiedDate);
		self.modifiedBy = ko.observable(modifiedBy);
		self.url = ko.observable("/Home/HistorySCE?tagNumber=" + tagNumber);
	}

	function Summary(color, colorSub, count, total) {
		var self = this;
		self.colorMain = ko.observable(color);
		self.colorSub = ko.observable(colorSub);
		self.count = ko.observable(count);
		self.total = ko.observable(total);
	}

	function initializeDataTable() {
		$.fn.dataTable.ext.sErrMode = 'none';
		dt = $('#SCEDashboardTable').DataTable({

			// DataTable configurations and options
			"ordering": true,
			"order": [[4, 'desc']],
			scrollX: true,
			"columns": [
				{
					"data": "tagNumber",
					"render": function (data, type, row, meta) {
						// Extract the observable value for "tagNumber"
						var tagNumber = ko.unwrap(data);
						// Render the cell content as a link with the specified URL
						return '<a href="' + row.url() + '">' + tagNumber + '</a>';
					}
				},
				{
					"data": "categoryName",
					"render": function (data, type, row, meta) {
						return row.categoryName();
					}
				},
				{
					"data": "SCEName",
					"render": function (data, type, row, meta) {
						return row.SCEName();
					}
				},
				{
					"data": "percentage",
					"render": function (data, type, row, meta) {
						// Extract the observable value for "percentage"
						var percentage = ko.unwrap(data);

						// Render the cell content as a colored div based on the "percentage" value
						return '<div style="background-color: ' + percentage + '; color: ' + percentage + '">' + percentage + '</div>';
					}
				},
				{
					"data": "modifiedDate",
					"render": function (data, type, row, meta) {
						return row.modifiedDate();
					}

				},
				{
					"data": "modifiedBy",
					"render": function (data, type, row, meta) {
						return row.modifiedBy();
					}
				},
			],
			createdRow: function (row, data, dataIndex) {
				ko.applyBindings(viewModel, row);

				// Apply event delegation for the buttons inside the DataTable
				dt.on('select.dt', () => {
					dt.searchPanes.rebuildPane([2, 3], true);
				});

				dt.on('deselect.dt', () => {
					dt.searchPanes.rebuildPane([2, 3], true);
				});

			},
		});

		dt.on('select.dt', () => {
			dt.searchPanes.rebuildPane([2, 3], true);
		});

		dt.on('deselect.dt', () => {
			dt.searchPanes.rebuildPane([2, 3], true);
		});
	}

	var self = this;
	self.list = ko.observableArray([]);
	self.sumList = ko.observableArray([]);

	self.getData = function () {
		showLoading();

		$.ajax({
			url: "/api/SCEEquipment/GetTotalInfoSCE/" + self.searchLocationId(),
			type: "GET",
			async: true,
			success: function (data) {
				self.list([]);
				var red = 0, yellow = 0, green = 0, total = 0;

				self.list(ko.utils.arrayMap(data, function (l) {
					if (l.Percentage >= 80) {
						green++;
						total++;
						return new SCE(l.TagNumber, l.CategoryName, l.SCEName, "green", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy);
					}
					else if ((l.Percentage >= 60) & (l.Percentage < 80)) {
						yellow++;
						total++;
						return new SCE(l.TagNumber, l.CategoryName, l.SCEName, "yellow", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy);
					}
					else if (l.Percentage < 60) {
						red++;
						total++;
						return new SCE(l.TagNumber, l.CategoryName, l.SCEName, "red", moment(l.ModifiedDate).format("DD MMM YYYY"), l.ModifiedBy);
					}
				}));

				self.greenSummary.count(green);
				self.greenSummary.total(total);

				self.yellowSummary.count(yellow);
				self.yellowSummary.total(total);

				self.redSummary.count(red);
				self.redSummary.total(total);
				
				// Update the DataTable with new data and options
				if (dt) {
					dt.clear().rows.add(self.list()).draw();

					dt.searchPanes.rebuildPane(3, true);
					if (dt.searchPanes()) {
						new $.fn.dataTable.SearchPanes(dt, {
							columns: [2,3],
							threshold: 1,
							dtOpts: {
								columnDefs: [
									{
										searchPanes: {
											show: true,
											options: [
												{ label: 'Green', value: 'green' },
												{ label: 'Yellow', value: 'yellow' },
												{ label: 'Red', value: 'red' }
											],
											label: 'Filter by Status',
										},
										targets: [3] // Index of the "Total Score" column
									}
								]
							}
						});
						dt.searchPanes.container().prependTo(dt.table().container());
						dt.searchPanes.resizePanes();
						dt.searchPanes.rebuildPane(2, 3, true);
					}
					//dt.searchPanes.rebuildPane([2, 3], true);
					//if (dt.searchPanes()) {
					//	new $.fn.dataTable.SearchPanes(dt, {
					//		columns: [2, 3],
					//		dtOpts: {
					//			columnDefs: [
					//				{
					//					searchPanes: {
					//						viewTotal: false,
					//						options: [
					//							{ label: 'Green', value: 'green' },
					//							{ label: 'Yellow', value: 'yellow' },
					//							{ label: 'Red', value: 'red' }
					//						],
					//						label: 'Filter by Score',
					//						show: false
					//					},
					//					targets: 3 // Index of the "Total Score" column
					//				}
					//			]
					//		}
					//	});
					//	dt.searchPanes.container().prependTo(dt.table().container());
					//	dt.searchPanes.resizePanes();
					//	dt.searchPanes.rebuildPane([2, 3], true);
					//}
				} else {
					initializeDataTable();
				}
			},
			error: function (xhr) {
				alert(xhr.responseText);
			},
			complete: function () {
				hideLoading();
			}
		});
	};

	self.searchLocation = function () {
		if (self.locationList.length == 0) {
			$.ajax({
				type: "GET",
				url: urlPath + "/api/masterSetting/GetCategory/null",
				success: function (data) {

					self.locationList = ko.utils.arrayMap(data, function (item) {
						return {
							id: item.id,
							text: item.categoryName
						};
					});


					$("#searchLocation").select2({
						placeholder: 'Search Terminal...',
						data: self.locationList
					});

					$("#searchLocation").val(self.searchLocationId()).change();
				},
				error: function (xhr) {
					alert(xhr.responseText);
				}
			});
		}
		else {
			$("#searchLocation").select2({
				placeholder: 'Search Terminal...',
				data: self.locationList
			});

			$("#searchLocation").val(self.searchLocationId()).change();
		}
	};

	self.clearSearchLocation = function () {
		$("#searchLocation").val(0).change();
	};

	self.searchLocation();

	//self.getData();
}



function getChartData() {
	$.ajax({
		type: 'GET',
		url: '/api/SCEEquipment/getChartSCE',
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
	viewModel = new ViewModel();
	ko.applyBindings(viewModel, document.getElementById('dashboardSCE'));

	//var isPrint = false;
	Chart.defaults.global.defaultFontSize = 8;
	if (screen.width < 1126) {
		Chart.defaults.global.defaultFontSize = 6;
	}
	var ctx1 = document.getElementById('totalChartRadar');
	var ctx2 = document.getElementById('totalChartDough');
	ctx1.onclick = function (evt) {
		window.location.href = "/Home/HistorySCE";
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
		window.location.href = "/Home/HistorySCE";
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
			text: "SECE",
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

});