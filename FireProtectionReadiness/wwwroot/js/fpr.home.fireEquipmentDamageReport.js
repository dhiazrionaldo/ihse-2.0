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

function DamageReport(Id, FlagStatus, Title, ReportBy, Remark, Date, FileName) {
    var self;
    self = this;

    self.Id = ko.observable(Id);
    self.FlagStatus = ko.observable(FlagStatus);
    self.Title = ko.observable(Title);
    self.Date = ko.observable(Date);
    self.ReportBy = ko.observable(ReportBy);
    self.Remark = ko.observable(Remark);
    self.FileName = ko.observable(FileName);


}

function DamageReportbyId(Id, FlagStatus, Title, Date, ReportBy, Remark, FileName) {
    var self;
    self = this;
    self.Id = ko.observable(ko.utils.unwrapObservable(Id));
    self.FlagStatus = ko.observable(ko.utils.unwrapObservable(FlagStatus));
    self.Title = ko.observable(ko.utils.unwrapObservable(Title));
    self.ReportBy = ko.observable(ko.utils.unwrapObservable(ReportBy));
    self.Remark = ko.observable(ko.utils.unwrapObservable(Remark));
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
    var link = '/Home/GetFileDamageReport/' + id;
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

    self.getDamageReportList = ko.observableArray([]);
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
    self.RemarkAdd = ko.observable();
    self.dataDamageStatus = ko.observableArray([]);
    self.OriginalDamageInstance = ko.observable();
    self.damageReportBeingPreview = ko.observable();
    self.damageBeingEdited = ko.observable();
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
                    } else if (action === 'PreviewDamageReport') {
                        viewModel.PreviewDamageReport(rowData);
                    } else if (action === 'DeleteDamageReport') {
                        viewModel.DeleteDamageReport(rowData);
                    } else if (action === 'EditDamageReport') {
                        viewModel.EditDamageReport(rowData);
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
        <a data-action="PreviewDamageReport" id="history" style="float:right; padding-right:10px">
            <span title="Preview Data" class="btn btn-dark glyphicon glyphicon-eye-open" aria-hidden="false"></span> 
        </a>`;

        // Check if the user is authenticated and isAdmin is true
        if (isAuthenticated && isAdmin) {
            buttonsHtml += `
            <a data-action="DeleteDamageReport" style="float:right; padding-right:10px">
                <span title="Delete Data" class="btn btn-danger glyphicon glyphicon-trash" aria-hidden="false"></span>
            </a>`;
        }

        // Check if the user is authenticated and isAdmin is true
        if (isAuthenticated && (isAdmin || isUserOrOperator)) {
            buttonsHtml += `
            <a data-action="EditDamageReport" style="float:right; padding-right:10px">
                <span title="Edit Data" class="btn btn-primary glyphicon glyphicon-pencil" aria-hidden="false"></span>
            </a>`;
        }

        // Return the HTML for the buttons
        return buttonsHtml;
    };

    self.getDamageReport = function () {
        showLoading();

        $.ajax({
            type: "GET",
            url: urlPath + "/api/EquipmentDamageReport/GetAllEquipmentDamageReport/" + self.searchLocationId() ,
            async: true,
            success: function (data) {
                var rows, rowInProgress, rowClose;
                rows = ko.utils.arrayMap(data, function (item) {
                    return new DamageReport(
                        item.Id,
                        item.FlagStatus,
                        item.Title,
                        item.ReportBy,
                        item.Remark,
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

                self.getDamageReportList(rows);
                self.totalAll(rows.length);
                self.totalInProgress(rowInProgress.length);
                self.totalClose(rowClose.length);

                // After clearing and adding new data to DataTable, rebuild the SearchPanes
                if (dt) {
                    dt.clear().rows.add(self.getDamageReportList()).draw();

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
                                            viewTotal: false,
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
                                            show: true
                                        },
                                        targets: 3 // Index of the "Total Score" column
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

    self.PreviewHistory = function (DamageReport) {
        var id = ko.utils.unwrapObservable(ko.utils.unwrapObservable(DamageReport).Id);
        var link = '/Home/FireDamageHistory/' + id;
        window.location = link;
    }
    self.PreviewDamageReport = function (damage) {

        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalDamageInstance(damage);

        // Copy the user data into a new instance for editing
        self.damageReportBeingPreview(new DamageReportbyId(damage.Id, damage.FlagStatus, damage.Title,
            damage.Date, damage.ReportBy, damage.Remark, damage.FileName));

        var Idpreview = document.getElementById("IdPreview").value;
        getGambar(Idpreview);
    };

    self.EditDamageReport = function (damage) {

        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalDamageInstance(damage);

        // Copy the user data into a new instance for editing
        self.damageBeingEdited(new DamageReportbyId(damage.Id, damage.FlagStatus, damage.Title,
            damage.Date, damage.ReportBy, damage.Remark, damage.FileName));
    };

    self.getFile = function () {
        var Id = document.getElementById("IdPreview").value;
        window.location = urlPath + "/Home/GetFileDamageReport?id=" + Id;
        $('#modalPreview').modal('hide');
    }

    self.DeleteDamageReport = function (DamageReport) {
        if (!DamageReport) {
            return false;
        }

        var title = ko.utils.unwrapObservable(ko.utils.unwrapObservable(DamageReport).Title);

        if (confirm('Are you sure that you want to delete ' + title + '?')) {
            //var value = document.getElementById("IdDataTable").value;
            $.ajax({
                type: "POST",
                url: urlPath + "/api/EquipmentDamageReport/DeleteEquipmentDamageReport?id=" + DamageReport.Id()

            }).done(function () {
                location.reload();
            }).error(function (xhr) {
                var jsonResponse = ko.utils.parseJson(xhr.responseText);
                $("#messages").removeClass("hidden");
                // $("#errorMessage").html(jsonResponse.message);
            });
        }
    };

    self.saveDamage = function () {

        var Id = document.getElementById("idEdit").value;
        var Title = document.getElementById("titleEdit").value;
        var Date = document.getElementById("dateEdit").value;
        var ReportBy = document.getElementById("reportByEdit").value;
        var Remark = document.getElementById("remarkEdit").value;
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
        fd.append('Remark', Remark);

        $('#loading').show();

        $.ajax({
            url: urlPath + "/api/EquipmentDamageReport/EditDamageReport/",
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
        fd.append('Remark', self.RemarkAdd());

        $('#loading').show();

        $.ajax({
            url: urlPath + "/api/EquipmentDamageReport/UploadDamageReport/",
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
    //self.getDamageReport();
};


$(document).ready(function () {
    viewModel = new ViewModel();
    ko.applyBindings(viewModel, document.getElementById('fireEquipmentReport'));
});

