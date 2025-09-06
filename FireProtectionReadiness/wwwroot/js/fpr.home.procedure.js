var urlPath = window.location.origin;

var viewModel;
var dataTotalSummary = 0;
var dataGreen = [];
var dataRed = [];
var dataYellow = [];
var tkiYellow = [];
var tkaYellow = [];
var tkoYellow = [];
var tkiGreen = [];
var tkaGreen = [];
var tkoGreen = [];
var tkiRed = [];
var tkaRed = [];
var tkoRed = [];
var STKGreen = [];
var STKYellow = [];
var STKRed = [];
var tko = [0, 0, 0];
var tka = [0, 0, 0];
var tki = [0, 0, 0];
var stk = [0, 0, 0];



$("#print").on("click", function () {
    window.print();
});

function getDataSummary() {
    $.ajax({
        url: urlPath + "/api/FireProcedure/GetDataFireProcedureSummary/",
        type: "GET",
        async: false,
        success: function (data) {
            dataTotalSummary = 0;

            dataGreen = [];
            dataRed = []; 
            dataYellow = [];

            tkiYellow = [];
            tkaYellow = [];
            tkoYellow = [];
            tkiGreen = [];
            tkaGreen = [];
            tkoGreen = [];
            tkiRed = [];
            tkaRed = [];
            tkoRed = [];
            STKGreen = [];
            STKYellow = [];
            STKRed = [];

            data.forEach(function (item) {
                dataTotalSummary += item.Total;
                if (item.CategoryName == 'TKI') {
                    if (item.Level == 'Green') {
                        tki[0]= item.Total;
                    }
                    else if (item.Level == 'Yellow') {
						tki[2] = item.Total;
                    }
                    else if (item.Level == 'Red') {
						tki[1] = item.Total;
                    }

                }
                else if (item.CategoryName == 'TKPA') {
                    if (item.Level == 'Green') {
                        tka[0]= item.Total;
                    }
                    else if (item.Level == 'Yellow') {
						tka[2] = item.Total;
                    }
                    else if (item.Level == 'Red') {
						tka[1] = item.Total;
                    }

                }
                else if (item.CategoryName == 'TKO') {
                    if (item.Level == 'Green') {
						tko[0] = item.Total;
                    }
                    else if (item.Level == 'Yellow') {
						tko[2] = item.Total;
                    }
                    else if (item.Level == 'Red') {
						tko[1] = item.Total;
                    }

                }
                else if (item.CategoryName == 'STK') {
                    if (item.Level == 'Green') {
                        stk[0] = item.Total;
                    }
                    else if (item.Level == 'Yellow') {
                        stk[2] = item.Total;
                    }
                    else if (item.Level == 'Red') {
                        stk[1] = item.Total;
                    }

                }
            });

         
        },
        error: function (xhr) {
            alert(xhr.responseText);
        }
    });
};

function ViewModel() {

    function DataSum(categoryName, total) {
        var self = this;
        self.categoryName = ko.observable(categoryName);
        self.total = ko.observable(total);
    }

    function FireProcedureList(id, docNo, docName, categoryName, fileName, contentType, fileSize, level, modifiedBy, modifiedDate ) {
        var self = this;
        self.id = ko.observable(id);
        self.docNo = ko.observable(docNo);
        self.docName = ko.observable(docName);
        self.categoryName = ko.observable(categoryName);
        self.fileName = ko.observable(fileName);
        self.contentType = ko.observable(contentType);
        self.fileSize = ko.observable(fileSize);
        self.level = ko.observable(level);
        self.modifiedBy = ko.observable(modifiedBy);
        self.modifiedDate = ko.observable(modifiedDate);
        
    }

    function Category(id, categoryName, modifiedBy, modifiedDate) {
        var self = this;
        self.id = ko.observable(id);
        self.categoryName = ko.observable(categoryName);
        self.modifiedBy = ko.observable(modifiedBy);
        self.modifiedDate = ko.observable(modifiedDate);
    }

    function Level(levelName) {
        var self = this;
        self.levelName = ko.observable(levelName);
    }


    var self = this;
    self.list = ko.observableArray([]);
    self.dataSum = ko.observableArray([]);
    self.dataCategory = ko.observableArray([]);
    self.dataLevel = ko.observableArray(
        [
            new Level("Green"),
            new Level("Red"),
            new Level("Yellow")
        ]
    );

    self.selectedCategory = ko.observable();
    self.selectedLevel = ko.observable();
    self.docNo = ko.observable();
    self.docName = ko.observable();
    self.editedData = ko.observable();

    self.getData = function () {
        $.ajax({
            url: urlPath + "/api/FireProcedure/GetDataFireProcedure/",
            type: "GET",
            async: false,
			success: function (data) {
				if (data !== null) {
					self.dataSum([]);
					self.dataSum(ko.utils.arrayMap(data.m_Item1, function (sum) {
						return new DataSum(sum.CategoryName, sum.Total);
					}));

					self.list([]);
                    self.list(ko.utils.arrayMap(data.m_Item2, function (l) {
                        return new FireProcedureList(l.Id, l.DocNo, l.DocName, l.CategoryName, l.FileName, l.ContentType, l.FileSize, l.Level, l.ModifiedBy, moment(l.ModifiedDate).format("DD MMM YYYY"))
					}));
				}
            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }

    self.getCategory = function () {
        $.ajax({
            url: urlPath + "/api/FireProcedure/GetCategoryFireProcedure/",
            type: "GET",
            success: function (data) {
                self.dataCategory(ko.utils.arrayMap(data, function (ctg) {
                    return new Category(ctg.Id, ctg.CategoryName, ctg.ModifiedBy, ctg.modifiedDate);
                }));

            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
	}

	self.DeleteProcedure = function (FireProcedureList) {
		if (!FireProcedureList) {
			return false;
		}

		var docNo = ko.utils.unwrapObservable(ko.utils.unwrapObservable(FireProcedureList).docNo);
		var id = ko.utils.unwrapObservable(ko.utils.unwrapObservable(FireProcedureList).id);

		if (confirm('Are you sure that you want to delete ' + docNo + '?')) {
			//var value = document.getElementById("example").value;
			$.ajax({
				type: "POST",
				url: urlPath + "/api/FireProcedure/DeleteProcedure?id=" + id

			}).done(function () {
				location.reload();
			}).error(function (xhr) {
				var jsonResponse = ko.utils.parseJson(xhr.responseText);
				$("#messages").removeClass("hidden");
				$("#errorMessage").html(jsonResponse.message);
			});
		}
	};

    self.uploadFile = function () {
        var fd = new FormData();
        if (!$("#postedFile")[0].files[0]) {
            alert("Please choose a file");
            return;
        }
        fd.append('FilePath', $("#postedFile")[0].files[0]);
        fd.append('DocNo', self.docNo());
        fd.append('DocName', self.docName());
        fd.append('CategoryId', self.selectedCategory().id());
        fd.append('Level', self.selectedLevel());
        fd.append('Id', 0);

        $.ajax({
            url: urlPath + "/api/FireProcedure/UploadFireProcedure/" ,
            data: fd,
            processData: false,
            contentType: false,
            type: 'POST',
            success: function (data) {
                alert(data);
                location.reload();
                $('#myModal').modal('hide');
            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }

    self.updateData = function (Procedure) {
        $('#editModal').modal('show');
        var cat = ko.utils.arrayFilter(self.dataCategory(), function (cat) {
            return cat.categoryName() == Procedure.categoryName();
        });
        self.selectedCategory(cat[0]);
        self.editedData(Procedure);
    };

    self.uploadUpdateFile = function (doc) {
        var fd = new FormData();
        var file = "";
        if (!$("#updatedFile")[0].files[0]) {
            file = "";
        }
        else {
            file = $("#updatedFile")[0].files[0];
        }
        fd.append('FilePath', file);
        fd.append('DocNo', doc.docNo());
        fd.append('DocName', doc.docName());
        fd.append('CategoryId', self.selectedCategory().id());
        fd.append('Level', doc.level());
        fd.append('Id', doc.id());
        
        $.ajax({
            url: urlPath + "/api/FireProcedure/UploadFireProcedure/",
            data: fd,
            processData: false,
            contentType: false,
            type: 'POST',
            success: function (data) {
                alert(data);
                $('#editModal').modal('hide');
                location.reload();
            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }

    self.getFile = function (data) {
        window.location = urlPath + "/Home/GetFileFireProcedure/" + data.id();
        //urlPath + "/Home/GetFileFireProcedure/" + data.id();
        //"https://docs.google.com/viewer?url=" + urlPath + "/Home/GetFileFireProcedure/" + data.id();
    }

    self.getData();
    self.getCategory();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('fireProcedure'));

getDataSummary();

$(document).ready(function () {
	var ctx1 = document.getElementById('TKOChart');
	var ctx2 = document.getElementById('TKPAChart');
    var ctx3 = document.getElementById('TKIChart'); 
    var ctx4 = document.getElementById('STKChart');

	if (ctx1 !== null) {
		var myChart1 = new Chart(ctx1, {
			type: 'doughnut',
			data: {
                labels: ['Green Level Count', 'Red Level Count', 'Yellow Level Count' ],
				datasets: [{
					label: '# Fire Procedure',
					data: tko, //[3, 20],
					backgroundColor: [
						'#1b5e20',
						'#ff0000',
						'#ffff00'
					],
					borderColor: [
						'#1b5e20',
						'#ff0000',
						'#ffff00'
					],
					borderWidth: 1
				}]
			},
			options: {
				aspectRatio: 1,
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
				text: "TKO",
				subText: ""
			}
		});
	}
    
	if (ctx2 !== null) {
		var myChart2 = new Chart(ctx2, {
			type: 'doughnut',
			data: {
                labels: ['Green Level Count', 'Red Level Count', 'Yellow Level Count'],
				datasets: [{
					label: '# Fire Procedure',
					data: tka,//[14, 20],
					backgroundColor: [
						'#1b5e20',
						'#ff0000',
						'#ffff00'
					],
					borderColor: [
						'#1b5e20',
						'#ff0000',
						'#ffff00'
					],
					borderWidth: 1
				}]
			},
			options: {
				aspectRatio: 1,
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
				text: "TKPA",
				subText: ""
			}
		});
	}

	if (ctx3 !== null) {
		var myChart3 = new Chart(ctx3, {
			type: 'doughnut',
			data: {
                labels: ['Green Level Count', 'Red Level Count', 'Yellow Level Count'],
				datasets: [{
					label: '# Fire Procedure',
					data: tki,//[3, 20],
					backgroundColor: [
						'#1b5e20',
						'#ff0000',
						'#ffff00'
					],
					borderColor: [
						'#1b5e20',
						'#ff0000',
						'#ffff00'
					],
					borderWidth: 1
				}]
			},
			options: {
				aspectRatio: 1,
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
				text: "TKI",
				subText: ""
			}
		});
    }

    if (ctx4 !== null) {
        var myChart4 = new Chart(ctx4, {
            type: 'doughnut',
            data: {
                labels: ['Green Level Count', 'Red Level Count', 'Yellow Level Count'],
                datasets: [{
                    label: '# Fire Procedure',
                    data: stk,//[3, 20],
                    backgroundColor: [
                        '#1b5e20',
                        '#ff0000',
                        '#ffff00'
                    ],
                    borderColor: [
                        '#1b5e20',
                        '#ff0000',
                        '#ffff00'
                    ],
                    borderWidth: 1
                }]
            },
            options: {
                aspectRatio: 1,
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
                text: "STK",
                subText: ""
            }
        });
    }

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
        let fontSize = (height / 150).toFixed(2); //120
        ctx.font = fontSize + "em sans-serif";
        ctx.fillStyle = "rgba(25,25,25,1)";
        ctx.textBaseline = "middle";

        let text = chart.config.centerText.text;
        let textX = Math.round((width - ctx.measureText(text).width) * 0.5);
        let textY = height / 2;
        let subText = chart.config.centerText.subText;
        let subTextX = Math.round((width - ctx.measureText(subText).width) * 0.5);
        let subTextY = (height / 1.7);
        ctx.fillText(text, textX, textY);
        ctx.fillText(subText, subTextX, subTextY);
        ctx.save();

    };

    $('#example').DataTable({
        initComplete: function () {
            this.api().columns().every(function (i) {
                var column = this;
                //var select = $('<select><option value=""></option></select>')
                //    .appendTo($(column.header()).empty())
                //    .on('change', function () {
                //        var val = $.fn.dataTable.util.escapeRegex(
                //            $(this).val()
                //        );

                //        column
                //            .search(val ? '^' + val + '$' : '', true, false)
                //            .draw();
                //    });

                //column.data().unique().sort().each(function (d, j) {
				//	var t;
				//	var s0 = d.indexOf(">", 5) + 1;
				//	var s1 = d.indexOf("<", 5);

				//	t = d.substring(s0, s1);

				//	select.append('<option value="' + t + '">' + t + '</option>')
               // });
            });
        },
		"ordering": true,
		"scrollY": "450px",
		"scrollCollapse": true,
		"scrollX": "true"
	});



	//$("#example").on("mousedown", "span.btn.btn-danger.deleteDataButton", function (e) {
	//	var table = $('#example').DataTable();
	//	var $row = $(this).closest("tr");
	//	var id = $row.find("td:first").text().trim();
	//	//var id = $row.find("td:first").text().trim();

	//	$.ajax({
	//		url: urlPath + "/api/FireProcedure/DeleteProcedure/"+ id,
	//		type: 'POST',
	//		success: function () {
	//			console.log("Delete Success");
	//			//table.row($(this).closest("tr")).remove().draw();
	//			$row.remove();

	//			viewModel.list.remove(function (item) {
	//				return item.id() == id;
	//			});
	//		},
	//		error: function (xhr) {
	//			console.log(xhr.responseText);
	//		}
	//	});
	//})


	//function testDelete() {
	//	if (confirm('Are you sure that you want to delete ' + title + '?')) {
	//		var value = document.getElementById("IdDataTable").value;
	//		$.ajax({
	//			type: "POST",
	//			url: urlPath + "/api/FireProcedure/DeleteProcedure?id=" + value

	//		}).done(function () {
	//			location.reload();
	//		}).error(function (xhr) {
	//			var jsonResponse = ko.utils.parseJson(xhr.responseText);
	//			$("#messages").removeClass("hidden");
	//			// $("#errorMessage").html(jsonResponse.message);
	//		});
	//	}
	//}

});