
var viewModel, dt;
var urlPath = window.location.origin;

function EquipmentDetail(id, equipmentName) {
    var self;

    self = this;
    self.id = ko.observable(id);
    self.equipmentName = ko.observable(equipmentName);
}

function ViewModel() {
    var self;
    self = this;
    self.searchLocationId = ko.observable(0);
    self.locationList = [];

    self.equipmentDetails = ko.observableArray([]);

    function DailyReport(id, shift, date, leader, operator1, operator2, fireman, helper1, helper2, helper3, fileName, edit) {
        var self = this;
        self.id = ko.observable(id);
        self.shift = ko.observable(shift);
        self.date = ko.observable(date);
        self.leader = ko.observable(leader);
        self.operator1 = ko.observable(operator1);
        self.operator2 = ko.observable(operator2);
        self.fireman = ko.observable(fireman);
        self.helper1 = ko.observable(helper1);
        self.helper2 = ko.observable(helper2);
		self.helper3 = ko.observable(helper3);
		self.fileName = ko.observable(fileName);
		self.contentType = ko.observable();
		self.size = ko.observable();
        self.data = ko.observable();
        self.edit = ko.observable(edit);
		self.shiftA = ko.observable(shift.substring(0, (shift.length - 2)));
        self.shiftB = ko.observable(shift.substring((shift.length - 1), shift.length));
        self.IdEquipmentDetailAdd = ko.observable("");
        self.dailyReportDetail = ko.observableArray([]);
        self.dailyReportFooter = ko.observableArray([]);
    }

    function DailyReportDetail(id, headerId, earlyTankLevel, latestTankLevel, time, area, activity, note, edit, EQDetailId) {
        var self = this;
        self.id = ko.observable(id);
        self.headerId = ko.observable(headerId);
        self.earlyTankLevel = ko.observable(earlyTankLevel);
        self.latestTankLevel = ko.observable(latestTankLevel);
        self.time = ko.observable(time);
        self.area = ko.observable(area);
        self.activity = ko.observable(activity);
        self.note = ko.observable(note);
        self.edit = ko.observable(edit);
        self.EQDetailId = ko.observable(EQDetailId);
    }

    function DailyReportFooter(id, headerId, item, bbmLevel, condition, edit) {
        var self = this;
        self.id = ko.observable(id);
        self.headerId = ko.observable(headerId);
        self.item = ko.observable(item);
        self.bbmLevel = ko.observable(bbmLevel);
        self.condition = ko.observable(condition);
        self.edit = ko.observable(edit);
    }

    var self = this;
    self.dailyReportList = ko.observableArray([]);
    self.dailyReport = ko.observable(new DailyReport(0, "Pagi", moment(new Date()).format("YYYY-MM-DD"), "", "", "", "", "", "", "", true));
	self.shiftAOptions = ko.observableArray(["Pagi 1", "Pagi 2", "Pagi 3", "Sore 1", "Sore 2", "Sore 3", "Malam 1", "Malam 2", "Malam 3"]);
    self.shiftBOptions = ko.observableArray(["A", "B", "C", "D"]);

    self.edit = function () {
        self.dailyReport().edit(!self.dailyReport().edit());
    }

    self.cancel = function () {
        $("#newData").modal("hide");
        $("#viewActivity").modal("hide");
    }

    self.newRow = function () {
        self.dailyReport().dailyReportDetail.push(new DailyReportDetail(0, 0, "", "", "", "", "", "", true));
    };

    self.newFooterRow = function () {
        self.dailyReport().dailyReportFooter.push(new DailyReportFooter(0, 0, "", "", "", true));
    };

    self.editRowVisible = function (e) {
        e.edit(!e.edit());
    };

    self.editFooterRowVisible = function (e) {
        e.edit(!e.edit());
    };

    self.deleteRow = function (e) {
        self.dailyReport().dailyReportDetail.remove(e);
    };

    self.deleteFooterRow = function (e) {
        self.dailyReport().dailyReportFooter.remove(e);
    };

    self.newReport = function () {
        self.dailyReport(new DailyReport(0, "Pagi 1 A", moment(new Date()).format("YYYY-MM-DD"), "", "", "", "", "", "", "", "", true));
        self.dailyReport().dailyReportDetail.push(new DailyReportDetail(0, 0, "", "", "", "", "", "", true));
        self.dailyReport().dailyReportFooter.push(new DailyReportFooter(0, 0, "", "", "", true));
        $("#newData").modal("show");
    }

    self.preview = function (e) {
        self.getDetailReport(e.id());
        $("#newData").modal('show');
    }

    self.previewActivity = function (e) {
        self.getDetailReport(e.id());
        $("#viewActivity").modal('show');
    }

    self.closeInput = function () {
        $("#newData").modal('show');
    }

    self.renderButtons = function (data) {
        var buttonsHtml = '<button class="btn btn-primary" data-action="preview">Add Excel</button>' +
            '<button class="btn btn-primary" data-action="previewActivity">Preview Activity</button>';

        // Check if the user is authenticated and isAdmin is true
        if (isAuthenticated && isAdmin) {
            buttonsHtml += '<button class="btn btn-danger" data-action="delete">Delete</button>';
        }

        // Check if the "fileName" property is not empty
        if (data.fileName()) {
            buttonsHtml += '<button class="btn btn-primary" data-action="getExcelFile">Preview Excel File</button>';
        }
        // Return the HTML for the buttons
        return buttonsHtml;
    };

    self.getListReport = function () {
        showLoading();

        $.ajax({
            url: "/api/Report/GetDataDailyReportList/" + self.searchLocationId(),
            type: "GET",
            async: true,
            success: function (data) {
                self.dailyReportList([]);
                self.dailyReportList(ko.utils.arrayMap(data, function (header) {
                    return new DailyReport(header.Id, header.Shift, moment(header.Date).format("DD MMMM YYYY"), header.Leader, header.Operator1, header.Operator2, header.Fireman, header.Helper1, header.Helper2, header.Helper3, header.FileName);
                }));

                // Update the DataTable with new data and options
                if (dt) {
                    dt.clear().rows.add(self.dailyReportList()).draw();
                } else {
                    dt = $('#report').DataTable({
                        "columns": [
                            { "data": "date" },
                            { "data": "shift" },
                            {
                                // Define custom rendering for the third column (index 2)
                                data: null,
                                render: function (data, type, row) {
                                    return viewModel.renderButtons(data);
                                },
                            }
                        ],
                        responsive: true,
                        "order": [[0, "desc"]],
                        processing: true,
                        createdRow: function (row, data, dataIndex) {
                            ko.applyBindings(viewModel, row);

                            // Apply event delegation for the buttons inside the DataTable
                            $(row).on('click', 'button[data-action]', function () {
                                var action = $(this).data('action');
                                var rowData = dt.row($(this).closest('tr')).data();
                                if (action === 'preview') {
                                    viewModel.preview(rowData);
                                } else if (action === 'previewActivity') {
                                    viewModel.previewActivity(rowData);
                                } else if (action === 'delete') {
                                    viewModel.delete(rowData);
                                } else if (action === 'getExcelFile') {
                                    viewModel.getExcelFile(rowData);
                                }
                            });
                        },
                    });
                }
            },
            error: function (xhr) {
                alert(xhr.responseText);
            },
            complete: function () {
                hideLoading();
            }
        });
    }

    self.getDetailReport = function (id) {
        $.ajax({
            url: "/api/Report/GetDataDailyReportDetail/" + id,
            type: "GET",
            success: function (data) {
                var header = data.m_Item1;
                var body = data.m_Item2;
                var footer = data.m_Item3;
				self.dailyReport(new DailyReport(header.Id, header.Shift, moment(header.Date).format("YYYY-MM-DD"), header.Leader, header.Operator1, header.Operator2, header.Fireman, header.Helper1, header.Helper2, header.Helper3, header.FileName, false));
                self.dailyReport().dailyReportDetail(ko.utils.arrayMap(body, function (item) {
                    return new DailyReportDetail(item.Id, item.HeaderId, item.EarlyTankLevel, item.LatestTankLevel, moment(item.Time).format("HH:mm"), item.Area, item.Activity, item.Note, false, item.EQDetailId);
                }));
                self.dailyReport().dailyReportFooter(ko.utils.arrayMap(footer, function (item) {
                    return new DailyReportFooter(item.Id, item.HeaderId, item.Item, item.BbmLevel, item.Condition, false);
                }));

				
            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }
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

	self.setTime = function () {
		$('.timepick').timepicker({
			showMeridian: false
		});
	}

	self.changeShift = function (e) {
		e.shift(e.shiftA() + " " + e.shiftB());
	}

	self.uploadFile = function () {
		var fd = new FormData();
		if (!$("#fileExcel")[0].files[0]) {
			alert("Please choose a file");
			return;
		}
		fd.append('FilePath', $("#fileExcel")[0].files[0]);
        fd.append('HeaderId', self.dailyReport().id());

        $('#loading').show();

		$.ajax({
			url: "/api/Report/UploadFileDailyReport/",
			data: fd,
			processData: false,
			contentType: false,
			type: 'POST',
            success: function (data) {
                $('#loading').hide();
                alert("Success Upload File!");
                location.reload();
			},
			error: function (xhr) {
                $('#loading').hide();
                alert(xhr.responseText);
			}
		});
	}

	self.getExcelFile = function (data) {
		window.location = urlPath + "/Home/GetFileDailyReport/" + data.id();
	}

    self.submitReport = function () {
        console.log(self.dailyReport());
        if (self.dailyReport().id() == 0) {
            var d = ko.toJSON(self.dailyReport());
            $.ajax({
                url: "/api/Report/AddDataDailyReport/",
                type: "POST",
                dataType: "json",
                contentType: 'application/json',
                data: d,
                success: function (data) {
                    alert("success submit report!!");
                    location.reload();
                    $("#newData").modal('hide');
                },
                error: function (xhr) {
					//alert(xhr.responseText);
					if (xhr.responseText = "Object reference not set to an instance of an object.") {
						alert("Add Data Failed! Please check time in activity is not empty!")
					}
                }
            });
        }
        else {
            var d = ko.toJSON(self.dailyReport());
            $.ajax({
                url: "/api/Report/UpdateDataDailyReport/",
                type: "POST",
                dataType: "json",
                contentType: 'application/json',
                data: d,
                success: function (data) {
                    alert("success submit report!!");
                    location.reload();
                    //$("#newData").modal('hide');
                },
                error: function (xhr) {
                    alert(xhr.responseText);
                }
            });
        }        
	}

	self.delete = function (data) {
		$.ajax({
			url: "/api/Report/DeleteDailyReport/" + data.id(),
			type: "DELETE",
			success: function (e) {
				self.dailyReportList.remove(data);
                alert("Successfully Deleted!");
                location.reload();
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
    }

    self.getEquipmentDetail = function () {
        $.ajax({
            url: urlPath + "/api/masterSetting/getEQDetail/null",
            type: "GET",
            success: function (data) {
                var eqDetail;
                eqDetail = ko.utils.arrayMap(data, function (eqd) {
                    return new EquipmentDetail(
                        eqd.id,
                        eqd.equipmentName
                    )
                    
                });
                self.equipmentDetails(eqDetail);
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.searchLocation();
    //self.getListReport();
    self.getEquipmentDetail();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('dailyReport'));


$(document).ready(function () {

});