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

function UnsafeActCondition(Id, FlagStatus, Title, ReportBy, Description, Function, Section, Date, FileName) {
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

function UnsafeActConditionbyId(Id, FlagStatus, Title, Date, ReportBy, Description, Function, Section, FileName) {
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
    var link = '/Home/GetFileUnsafeActCondition/' + id;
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

    self.getUnsafeActConditionList = ko.observableArray([]);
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
    self.dataUnsafeActConditionStatus = ko.observableArray([]);
    self.OriginalUnsafeActConditionInstance = ko.observable();
    self.unsafeActConditionBeingPreview = ko.observable();
    self.unsafeActConditionBeingEdited = ko.observable();
    self.filter = ko.observable('');
    self.totalInProgress = ko.observable(0);
    self.totalClose = ko.observable(0);
    self.totalAll = ko.observable(0);

    function initializeDatatable() {
        $.fn.dataTable.ext.sErrMode = 'none';
        dt = $('#TableUnsafeActCondition').DataTable({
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
                    } else if (action === 'PreviewUnsafeActCondition') {
                        viewModel.PreviewUnsafeActCondition(rowData);
                    } else if (action === 'DeleteUnsafeActCondition') {
                        viewModel.DeleteUnsafeActCondition(rowData);
                    } else if (action === 'EditUnsafeActCondition') {
                        viewModel.EditUnsafeActCondition(rowData);
                    }

                    dt.on('select.dt', () => {
                        dt.searchPanes.rebuildPane([2, 3], true);
                    });

                    dt.on('deselect.dt', () => {
                        dt.searchPanes.rebuildPane([2, 3], true);
                    });
                });

            },
        });

    }

    self.renderButtons = function (data) {
        var buttonsHtml = `
        <a data-action="PreviewHistory" id="history" style="float:right; padding-right:10px">
            <span title="History" class="btn btn-default glyphicon glyphicon-search" aria-hidden="false"></span> 
        </a>
        <a data-action="PreviewUnsafeActCondition" id="history" style="float:right; padding-right:10px">
            <span title="Preview Data" class="btn btn-dark glyphicon glyphicon-eye-open" aria-hidden="false"></span> 
        </a>`;

        // Check if the user is authenticated and isAdmin is true
        if (isAuthenticated && isAdmin) {
            buttonsHtml += `
            <a data-action="DeleteUnsafeActCondition" style="float:right; padding-right:10px">
                <span title="Delete Data" class="btn btn-danger glyphicon glyphicon-trash" aria-hidden="false"></span>
            </a>`;
        }

        // Check if the user is authenticated and isAdmin is true
        if (isAuthenticated && (isAdmin || isUserOrOperator)) {
            buttonsHtml += `
            <a data-action="EditUnsafeActCondition" style="float:right; padding-right:10px">
                <span title="Edit Data" class="btn btn-primary glyphicon glyphicon-pencil" aria-hidden="false"></span>
            </a>`;
        }

        // Return the HTML for the buttons
        return buttonsHtml;
    };

    self.getUnsafeActCondition = function () {
        showLoading();

        $.ajax({
            type: "GET",
            url: urlPath + "/api/UnsafeActCondition/GetAllUnsafeActCondition/" + self.searchLocationId(),
            async: true,
            success: function (data) {
                var rows, rowInProgress, rowClose;
                rows = ko.utils.arrayMap(data, function (item) {
                    return new UnsafeActCondition(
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

                self.getUnsafeActConditionList(rows);
                self.totalAll(rows.length);
                self.totalInProgress(rowInProgress.length);
                self.totalClose(rowClose.length);

                // After clearing and adding new data to DataTable, rebuild the SearchPanes
                if (dt) {
                    dt.clear().rows.add(self.getUnsafeActConditionList()).draw();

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

    self.PreviewHistory = function (UnsafeActCondition) {
        var id = ko.utils.unwrapObservable(ko.utils.unwrapObservable(UnsafeActCondition).Id);
        var link = '/Home/UnsafeActConditionHistory/' + id;
        window.location = link;
    }
    self.PreviewUnsafeActCondition = function (unsafeactcondition) {

        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalUnsafeActConditionInstance(unsafeactcondition);

        // Copy the user data into a new instance for editing
        self.unsafeActConditionBeingPreview(new UnsafeActConditionbyId(unsafeactcondition.Id, unsafeactcondition.FlagStatus, unsafeactcondition.Title,
            unsafeactcondition.Date, unsafeactcondition.ReportBy, unsafeactcondition.Description, unsafeactcondition.Function, unsafeactcondition.Section, unsafeactcondition.FileName));

        var Idpreview = document.getElementById("IdPreview").value;
        getGambar(Idpreview);
    };

    self.EditUnsafeActCondition = function (unsafeactcondition) {

        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalUnsafeActConditionInstance(unsafeactcondition);

        // Copy the user data into a new instance for editing
        self.unsafeActConditionBeingEdited(new UnsafeActConditionbyId(unsafeactcondition.Id, unsafeactcondition.FlagStatus, unsafeactcondition.Title,
            unsafeactcondition.Date, unsafeactcondition.ReportBy, unsafeactcondition.Description, unsafeactcondition.Function, unsafeactcondition.Section, unsafeactcondition.FileName));
    };

    self.getFile = function () {
        var Id = document.getElementById("IdPreview").value;
        window.location = urlPath + "/Home/GetFileUnsafeActCondition?id=" + Id;
        $('#modalPreview').modal('hide');
    }

    self.DeleteUnsafeActCondition = function (unsafeactcondition) {
        if (!unsafeactcondition) {
            return false;
        }

        var title = ko.utils.unwrapObservable(ko.utils.unwrapObservable(unsafeactcondition).Title);

        if (confirm('Are you sure that you want to delete ' + title + '?')) {
            //var value = document.getElementById("IdDataTable").value;
            $.ajax({
                type: "POST",
                url: urlPath + "/api/UnsafeActCondition/DeleteUnsafeActCondition?id=" + unsafeactcondition.Id()

            }).done(function () {
                location.reload();
            }).error(function (xhr) {
                var jsonResponse = ko.utils.parseJson(xhr.responseText);
                $("#messages").removeClass("hidden");
                // $("#errorMessage").html(jsonResponse.message);
            });
        }
    };

    self.saveUnsafeActCondition = function () {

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

        $.ajax({
            url: urlPath + "/api/UnsafeActCondition/EditUnsafeActCondition/",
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
            url: urlPath + "/api/UnsafeActCondition/UploadUnsafeActCondition/",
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
    //self.getUnsafeActCondition();
};

$(document).ready(function () {
    viewModel = new ViewModel();
    ko.applyBindings(viewModel, document.getElementById('unsafeActConditionReport'));

});