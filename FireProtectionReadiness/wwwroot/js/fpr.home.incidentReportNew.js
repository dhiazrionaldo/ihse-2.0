var dt;
var urlPath = window.location.origin;

ko.bindingHandlers['modal'] = {
    init: function (element, valueAccessor, allBindingsAccessor) {
        var allBindings = allBindingsAccessor();
        var $element = $(element);
        $element.addClass('hide modal');

        if (allBindings.modalOptions && allBindings.modalOptions.beforeClose) {
            $element.on('hide', function () {
                var value = ko.utils.unwrapObservable(valueAccessor());
                return allBindings.modalOptions.beforeClose(value);
            });
        }
    },
    update: function (element, valueAccessor) {
        var value = ko.utils.unwrapObservable(valueAccessor());
        if (value) {
            $(element).removeClass('hide').modal('show');
        } else {
            $(element).modal('hide');
        }
    }
};

ko.bindingHandlers.dateString = {
    update: function (element, valueAccessor, allBindingsAccessor, viewModel) {
        var value = valueAccessor(),
            allBindings = allBindingsAccessor();
        var valueUnwrapped = ko.utils.unwrapObservable(value);
        var pattern = allBindings.datePattern || 'mmmm d, yyyy';
        if (valueUnwrapped == undefined || valueUnwrapped == null) {
            $(element).text("");
        }
        else {
            var date = moment(valueUnwrapped, "YYYY-MM-DDTHH:mm:ss"); //new Date(Date.fromISO(valueUnwrapped));
            $(element).text(moment(date).format(pattern));
        }
    }
};

function IncidentReportNew(Id, FlagStatus, Title, ReportBy, Description, Function, Section, Date, FileName) {
    var self;
    self = this;

    self.Id = ko.observable(Id);
    self.FlagStatus = ko.observable(FlagStatus);
    self.Title = ko.observable(Title);
    self.Date = ko.observable(Date);
    self.ReportBy = ko.observable(ReportBy);
    self.Description = ko.observable(Description);
    self.Function = ko.observable(Function);
    self.Section = ko.observable(Section);
    self.FileName = ko.observable(FileName);


}

function IncidentReportNewbyId(Id, FlagStatus, Title, Date, ReportBy, Description, Function, Section, FileName) {
    var self;
    self = this;
    self.Id = ko.observable(ko.utils.unwrapObservable(Id));
    self.FlagStatus = ko.observable(ko.utils.unwrapObservable(FlagStatus));
    self.Title = ko.observable(ko.utils.unwrapObservable(Title));
    self.ReportBy = ko.observable(ko.utils.unwrapObservable(ReportBy));
    self.Description = ko.observable(ko.utils.unwrapObservable(Description));
    self.Function = ko.observable(ko.utils.unwrapObservable(Function));
    self.Section = ko.observable(ko.utils.unwrapObservable(Section));
    self.Date = ko.observable(ko.utils.unwrapObservable(Date).substring(0, 10));
    self.FileName = ko.observable(ko.utils.unwrapObservable(FileName));

}

function flag(flag, id) {
    var self;
    self = this;
    this.flag = flag;
    this.id = id;
}

function getGambar(id) {
    var link = '/Home/GetFileIncidentReportNew/' + id;
    document.getElementById("gambar").src = link;
}

$("#print").on("click", function () {
    window.print();
});



function ViewModel() {
    var self;

    self = this;
    self.searchLocationId = ko.observable(0);
    self.locationList = [];

    self.getIncidentReportNewList = ko.observableArray([]);
    self.selectedStatus = ko.observable();
    self.flag = ko.observableArray([
        new flag("In Progress", "0"),
        new flag("Close", "1")
    ]);

    self.selectedFlag = ko.observable();
    self.selectedStatusEdit = ko.observable();
    self.TitleAdd = ko.observable();
    self.StatusAdd = ko.observable();
    self.DateAdd = ko.observable();
    self.ReportByAdd = ko.observable();
    self.DescriptionAdd = ko.observable();
    self.FunctionAdd = ko.observable();
    self.SectionAdd = ko.observable();
    self.dataIncidentStatus = ko.observableArray([]);
    self.OriginalIncidentInstance = ko.observable();
    self.incidentReportBeingPreview = ko.observable();
    self.incidentBeingEdited = ko.observable();
    self.filter = ko.observable('');
    self.totalInProgress = ko.observable(0);
    self.totalClose = ko.observable(0);
    self.totalAll = ko.observable(0);

    function initializeDatatable() {
        $.fn.dataTable.ext.sErrMode = 'none';
        dt = $('#TableFireDamage').DataTable({
            "ordering": true,
            "order": [[4, 'desc']],
            "columns": [
                {
                    "data": "Id",
                    "visible": false,
                    "render": function (data, type, row) {
                        return row.Id();
                    }
                },
                {
                    "data": "Title",
                    "render": function (data, type, row) {
                        return row.Title();
                    }
                },
                {
                    "data": "ReportBy",
                    "render": function (data, type, row) {
                        return row.ReportBy();
                    }
                },
                {
                    "data": "FlagStatus",
                    "render": function (data, type, row) {
                        return row.FlagStatus() === 0 ? 'In Progress' : 'Close';
                    }
                },
                {
                    "data": "Date",
                    "render": function (data, type, row) {
                        return moment(row.Date()).format('DD MMM YYYY');
                    }
                },
                {
                    "data": null,
                    "render": function (data, type, row) {
                        return viewModel.renderButtons(data);
                    }
                }
            ],
            createdRow: function (row, data, dataIndex) {
                ko.applyBindings(viewModel, row);

                // Apply event delegation for the buttons inside the DataTable
                $(row).on('click', 'a[data-action]', function () {
                    var action = $(this).data('action');
                    var rowData = dt.row($(this).closest('tr')).data();

                    if (action === 'PreviewHistory') {
                        viewModel.PreviewHistory(rowData);
                    } else if (action === 'PreviewIncidentReportNew') {
                        viewModel.PreviewIncidentReportNew(rowData);
                    } else if (action === 'DeleteIncidentReportNew') {
                        viewModel.DeleteIncidentReportNew(rowData);
                    } else if (action === 'EditIncidentReportNew') {
                        viewModel.EditIncidentReportNew(rowData);
                    }

                    dt.on('select.dt', () => {
                        dt.searchPanes.rebuildPane([2, 3], true);
                    });

                    dt.on('deselect.dt', () => {
                        dt.searchPanes.rebuildPane([2, 3], true);
                    });
                });
            }
        });
    }

    self.renderButtons = function (data) {
        var buttonsHtml = `
        <a data-action="PreviewHistory" id="history" style="float:right; padding-right:10px">
            <span title="History" class="btn btn-default glyphicon glyphicon-search" aria-hidden="false"></span> 
        </a>
        <a data-action="PreviewIncidentReportNew" id="history" style="float:right; padding-right:10px">
            <span title="Preview Data" class="btn btn-dark glyphicon glyphicon-eye-open" aria-hidden="false"></span> 
        </a>`;

        // Check if the user is authenticated and isAdmin is true
        if (isAuthenticated && isAdmin) {
            buttonsHtml += `
            <a data-action="DeleteIncidentReportNew" style="float:right; padding-right:10px">
                <span title="Delete Data" class="btn btn-danger glyphicon glyphicon-trash" aria-hidden="false"></span>
            </a>`;
        }

        // Check if the user is authenticated and isAdmin is true
        if (isAuthenticated && (isAdmin || isUserOrOperator)) {
            buttonsHtml += `
            <a data-action="EditIncidentReportNew" style="float:right; padding-right:10px">
                <span title="Edit Data" class="btn btn-primary glyphicon glyphicon-pencil" aria-hidden="false"></span>
            </a>`;
        }

        // Return the HTML for the buttons
        return buttonsHtml;
    };

    self.getIncidentReportNew = function () {
        showLoading();

        $.ajax({
            type: "GET",
            url: urlPath + "/api/IncidentReportNew/GetAllIncidentReportNew/" + self.searchLocationId(),
            async: true,
            success: function (data) {
                var rows, rowInProgress, rowClose;
                rows = ko.utils.arrayMap(data, function (item) {
                    return new IncidentReportNew(
                        item.Id,
                        item.FlagStatus,
                        item.Title,
                        item.ReportBy,
                        item.Description,
                        item.Function,
                        item.Section,
                        item.Date,
                        item.FileName
                    );
                });
                rowInProgress = data.filter((d) => {
                    return d.FlagStatus == 0;
                });
                rowClose = data.filter((d) => {
                    return d.FlagStatus == 1;
                });

                self.getIncidentReportNewList(rows);
                self.totalAll(rows.length);
                self.totalInProgress(rowInProgress.length);
                self.totalClose(rowClose.length);

                // After clearing and adding new data to DataTable, rebuild the SearchPanes
                if (dt) {
                    dt.clear().rows.add(self.getIncidentReportNewList()).draw();

                    // Rebuild the SearchPanes after updating the DataTable
                    dt.searchPanes.rebuildPane(3, true);
                    if (dt.searchPanes()) {
                        new $.fn.dataTable.SearchPanes(dt, {
                            columns: [3],
                            threshold: 1,
                            dtOpts: {
                                columnDefs: [
                                    {
                                        searchPanes: {
                                            show: true,
                                            options: [
                                                {
                                                    label: 'Close',
                                                    value: function (rowData, rowIdx) {
                                                        return rowData[3] == 'Close';
                                                    }
                                                },
                                                {
                                                    label: 'In Progress',
                                                    value: function (rowData, rowIdx) {
                                                        return rowData[3] == 'In Progress';
                                                    }
                                                }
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
                } else {
                    initializeDatatable();
                }

            },
            error: function (xhr) {
                var jsonResponse = ko.utils.parseJson(xhr.responseText);
                $("#messages").removeClass("hidden");
                $("#errorMessage").html(jsonResponse.message);
            },
            complete: function () {
                hideLoading();
            }
        });
    };

    self.PreviewHistory = function (IncidentReportNew) {
        var id = ko.utils.unwrapObservable(ko.utils.unwrapObservable(IncidentReportNew).Id);
        var link = '/Home/IncidentReportNewHistory/' + id;
        window.location = link;
    }
    self.PreviewIncidentReportNew = function (incident) {

        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalIncidentInstance(incident);

        // Copy the user data into a new instance for editing
        self.incidentReportBeingPreview(new IncidentReportNewbyId(incident.Id, incident.FlagStatus, incident.Title,
            incident.Date, incident.ReportBy, incident.Description, incident.Function, incident.Section, incident.FileName));

        var Idpreview = document.getElementById("IdPreview").value;
        getGambar(Idpreview);
    };

    self.EditIncidentReportNew = function (incident) {

        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalIncidentInstance(incident);

        // Copy the user data into a new instance for editing
        self.incidentBeingEdited(new IncidentReportNewbyId(incident.Id, incident.FlagStatus, incident.Title,
            incident.Date, incident.ReportBy, incident.Description, incident.Function, incident.Section, incident.FileName));
    };

    self.getFile = function () {
        var Id = document.getElementById("IdPreview").value;
        window.location = urlPath + "/Home/GetFileIncidentReportNew?id=" + Id;
        $('#modalPreview').modal('hide');
    }

    self.DeleteIncidentReportNew = function (IncidentReport) {
        if (!IncidentReport) {
            return false;
        }

        var title = ko.utils.unwrapObservable(ko.utils.unwrapObservable(IncidentReport).Title);

        if (confirm('Are you sure that you want to delete ' + title + '?')) {
            //var value = document.getElementById("IdDataTable").value;
            $.ajax({
                type: "POST",
                url: urlPath + "/api/IncidentReportNew/DeleteIncidentReportNew?id=" + IncidentReport.Id()

            }).done(function () {
                location.reload();
            }).error(function (xhr) {
                var jsonResponse = ko.utils.parseJson(xhr.responseText);
                $("#messages").removeClass("hidden");
                // $("#errorMessage").html(jsonResponse.message);
            });
        }
    };

    self.saveIncident = function () {

        var Id = document.getElementById("idEdit").value;
        var Title = document.getElementById("titleEdit").value;
        var Date = document.getElementById("dateEdit").value;
        var ReportBy = document.getElementById("reportByEdit").value;
        var Description = document.getElementById("descriptionEdit").value;
        var Function = document.getElementById("functionEdit").value;
        var Section = document.getElementById("sectionEdit").value;
        var e = document.getElementById("edtFlagId");
        var thevalue = e.options[e.selectedIndex].text;
        if (thevalue == "In Progress") {
            thevalue = 0
        } else {
            thevalue = 1
        }
        var fd = new FormData();
        if (!$("#postedFileEdit")[0].files[0]) {
            alert("Please choose a file");
            return;
        }
        fd.append('FilePath', $("#postedFileEdit")[0].files[0]);
        fd.append('Id', Id);
        fd.append('Title', Title);
        fd.append('FlagStatus', thevalue);
        fd.append('Date', Date);
        fd.append('ReportBy', ReportBy);
        fd.append('Description', Description);
        fd.append('Function', Function);
        fd.append('Section', Section);


        $('#loading').show();
        console.log($("#postedFileEdit")[0].files[0]);

        $.ajax({
            url: urlPath + "/api/IncidentReportNew/EditIncidentReportNew/",
            data: fd,
            processData: false,
            contentType: false,
            type: 'POST',
            success: function (data) {
                $('#loading').hide();
                alert(data);
                location.reload();
            },
            error: function (xhr) {
                $('#loading').hide();
                alert(xhr.responseText);
            }
        });
    }
    self.uploadFile = function () {
        var e = document.getElementById("flagId");
        var thevalue = e.options[e.selectedIndex].text;
        if (thevalue == "In Progress") {
            thevalue = 0
        } else {
            thevalue = 1
        }
        var fd = new FormData();
        if (!$("#postedFile")[0].files[0]) {
            alert("Please choose a file");
            return;
        }
        fd.append('FilePath', $("#postedFile")[0].files[0]);
        fd.append('FlagStatus', thevalue);
        fd.append('Title', self.TitleAdd());
        fd.append('Date', self.DateAdd());
        fd.append('ReportBy', self.ReportByAdd());
        fd.append('Description', self.DescriptionAdd());
        fd.append('Function', self.FunctionAdd());
        fd.append('Section', self.SectionAdd());


        $('#loading').show();

        $.ajax({
            url: urlPath + "/api/IncidentReportNew/UploadIncidentReportNew/",
            data: fd,
            processData: false,
            contentType: false,
            type: 'POST',
            success: function (data) {
                $('#loading').hide();
                alert(data);
                location.reload();
            },
            error: function (xhr) {
                $('#loading').hide();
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

    self.searchLocation();
    //self.getIncidentReportNew();
};

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('fireEquipmentReport'));

$(document).ready(function () {
    //if (dt) {
    //    dt.clear().rows.add(self.dailyReportList()).draw();
    //} else {
        //dt = $('#TableFireDamage').DataTable({
        //    "columns": [
        //        { "data": "Id", "visible": false },
        //        { "data": "Title" },
        //        { "data": "ReportBy" },
        //        {
        //            "data": "FlagStatus", "render": function (data, type, row) {
        //                return data === 0 ? 'In Progress' : 'Close';
        //            }
        //        },
        //        { "data": "Date" },
        //        {
        //            "data": null,
        //            "render": function (data, type, row) {
        //                return viewModel.renderButtons(data);
        //            }
        //        }
        //    ],
        //    "ordering": true,
        //    "order": [[4, 'desc']],
        //    dom: 'Plfrtip'
        //});
    //}
   
   
});