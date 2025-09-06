var self;
self = this;
var urlPath = window.location.origin;

ko.bindingHandlers.datepicker = {
    init: function (element, valueAccessor, allBindingsAccessor) {
        var options = {
            dateFormat: "yy-mm",
            changeMonth: true,
            changeYear: true,
            defaultDate: new Date(valueAccessor()()) ,
            showButtonPanel: true,
            onClose: function (dateText, inst) {


                function isDonePressed() {
                    return ($('#ui-datepicker-div').html().indexOf('ui-datepicker-close ui-state-default ui-priority-primary ui-corner-all ui-state-hover') > -1);
                }

                if (isDonePressed()) {
                    var month = $("#ui-datepicker-div .ui-datepicker-month :selected").val();
                    var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                    $(this).datepicker('setDate', new Date(year, month, 1)).trigger('change');

                    $('.date-picker').focusout()//Added to remove focus from datepicker input box on selecting date
                }
            },
            beforeShow: function (input, inst) {

                inst.dpDiv.addClass('month_year_datepicker')

                if ((datestr = $(this).val()).length > 0) {
                    year = datestr.substring(0, 4);
                    month = datestr.substring(5, 7);
                    $(this).datepicker('option', 'defaultDate', new Date(year, month - 1, 1));
                    $(this).datepicker('setDate', new Date(year, month - 1, 1));
                    $(".ui-datepicker-calendar").hide();
                }
            }
        };
        $(element).datepicker(options);

        var defaultDate = new Date(valueAccessor()());

        if ((new Date().getMonth() != defaultDate.getMonth()) || (new Date().getFullYear() != defaultDate.getFullYear())) {
            $(element).datepicker('setDate', defaultDate).trigger('change');
        }            

        //handle the field changing
        ko.utils.registerEventHandler(element, "change", function () {
            var observable = valueAccessor();
            observable($(element).val());
        });

        //handle disposal (if KO removes by the template binding)
        ko.utils.domNodeDisposal.addDisposeCallback(element, function () {
            $(element).datepicker("destroy");
        });
    }
};

function totalData(TotalReminderData) {
    var self;
    self = this;

    self.TotalReminderData = ko.observable(TotalReminderData);
}

function addData(IdEquipmentDetailAdd, TitleAdd, DescriptionAdd, DueDateAdd) {
    var self;

    self = this;
    self.IdEquipmentDetailAdd = ko.observable(IdEquipmentDetailAdd);
    self.TitleAdd = ko.observable(TitleAdd);
    self.DescriptionAdd = ko.observable(DescriptionAdd);
    self.DueDateAdd = ko.observable(DueDateAdd);

}
function Process(IdReminder, IdEquipmentDetail, Title, Description, DueDate, CreatedDateUtc, CreatedBy) {
    var self;

    self = this;
    self.IdReminder = ko.observable(IdReminder);
    self.IdEquipmentDetail = ko.observable(IdEquipmentDetail);
    self.Title = ko.observable(Title);
    self.Description = ko.observable(Description);
    self.DueDate = ko.observable(DueDate.substring(0, 7));
    self.CreatedDateUtc = ko.observable(ko.utils.unwrapObservable(CreatedDateUtc).substring(0, 10));
    self.CreatedBy = ko.observable(CreatedBy);

    self.hapus = function (item) {
        var selectedItem, value;
        selectedItem = item;

        value = {
            IdReminder: selectedItem.IdReminder()
        };

        var data = ko.toJSON(value);

        if (window.confirm('Are you sure you want Delete ?')) {
            $.ajax({
                type: "POST",
                url: urlPath + "/api/Reminder/DeleteReminder",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                data: data
            }).done(function () {
                location.reload();
            }).error(function (xhr) {
                var jsonResponse = ko.utils.parseJson(xhr.responseText);
                $("#messages").removeClass("hidden");
                $("#errorMessage").html(jsonResponse.message);
            });
        } else {
            console.log('cancel');
        }
    }
};

function EquipmentDetail(id, equipmentName) {
    var self;

    self = this;
    self.id = ko.observable(id);
    self.equipmentName = ko.observable(equipmentName);
}

function ReminderNotification(title, dueDate, tagNumber) {
    var self;

    self = this;
    self.title = ko.observable(title);
    self.dueDate = ko.observable(dueDate);
    self.tagNumber = ko.observableArray(tagNumber);
}

function PartReminder(equipmentName, tagNumber, partName, location) {
    var self;

    self = this;
    self.equipmentName = ko.observable(equipmentName);
    self.tagNumber = ko.observable(tagNumber);
    self.partName = ko.observable(partName);
    self.location = ko.observable(location);
}

function ViewModel() {
    var self;

    self = this;
    self.reminderModelSetting = ko.observableArray([]);
    self.dailyReminders = ko.observableArray([]);
    self.weeklyReminders = ko.observableArray([]);
    self.monthlyReminders = ko.observableArray([]);
    self.yearlyReminders = ko.observableArray([]);
    self.equipmentDetails = ko.observableArray([]);
    self.dailyNotifications = ko.observableArray([]);
    self.weeklyNotifications = ko.observableArray([]);
    self.monthlyNotifications = ko.observableArray([]);
    self.yearlyNotifications = ko.observableArray([]);
    self.totalReminder = ko.observableArray([]);
    self.IdEquipmentDetailAdd = ko.observable("");
    self.TitleAdd = ko.computed(function () {
        return $("#dropdown option[value='" + self.IdEquipmentDetailAdd() + "']").text();
    });
    self.DescriptionAdd = ko.observable("");
    self.DueDateAdd = ko.observable("");
    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();
    today = yyyy + '-' + mm + '-' + dd;
    self.newData = ko.observable(new Process(0, 0, '', '', today.substring(0,7), today, 'user'));
	self.searchEQDetailId = ko.observable(0);
    self.eqDetailList = [];
    self.totalDaily = ko.observable(0);
    self.totalWeekly = ko.observable(0);
    self.totalMonthly = ko.observable(0);
    self.totalYearly = ko.observable(0);

    self.getReminderSetting = function () {

        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetAllReminder",
            async: false,
        }).done(function (data) {
            self.reminderModelSetting([]);
            self.reminderModelSetting(ko.utils.arrayMap(data, function (item) {
                return new Process(item.IdReminder, item.IdEquipmentDetail, item.Title, item.Description, item.DueDate,
                    item.CreatedDateUtc, item.CreatedBy);
            }));
        }).error(function (xhr) {
           alert(xhr.responseText);
        });
    };

    self.getDailyReminder = function (eqDetailId) {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetDailyReminder/" + eqDetailId,
            success: function (data) {
                self.dailyReminders([]);
                self.dailyReminders(ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.EquipmentName, item.TagNumber, item.PartName, item.LocationName);
                }));
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.getWeeklyReminder = function (eqDetailId) {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetWeeklyReminder/" + eqDetailId,
            success: function (data) {
                self.weeklyReminders([]);
                self.weeklyReminders(ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.EquipmentName, item.TagNumber, item.PartName, item.LocationName);
                }));
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.getMonthlyReminder = function (eqDetailId) {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetMonthlyReminder/" + eqDetailId,
            success: function (data) {
                self.monthlyReminders([]);
                self.monthlyReminders(ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.TagNumber, item.PartName, item.LocationName);
                }));
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.getYearlyReminder = function (eqDetailId) {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetYearlyReminder/" + eqDetailId,
            success: function (data) {
                self.yearlyReminders([]);
                self.yearlyReminders(ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.EquipmentName, item.TagNumber, item.PartName, item.LocationName);
                }));
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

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

    self.getNotifications = function () {
        $.ajax({
            url: urlPath + "/api/reminder/GetReminderNotification",
            type: "GET",
            success: function (data) {
                var compare = '', children = [];
                if (data.length > 0) {
                    ko.utils.arrayForEach(data, function (n, i) {
                        if (compare == n.Title) {
                            children.push({ tagNumber: (n.TagNumber), lastInspectionDate: (moment(n.LastInspectionDate).format('DD MMM YYYY')) });
                            if (data[i + 1] ? (n.Title != data[i + 1].Title) : true) {
                                self.notifications.push(new ReminderNotification(
                                    n.Title,
                                    (" | Due Date: " + moment(n.DueDate).format('MMM YYYY')),
                                    children
                                ));
                            }
                        }
                        else {
                            compare = n.Title;
                            children = [];
                            children.push({ tagNumber: (n.TagNumber), lastInspectionDate: (moment(n.LastInspectionDate).format('DD MMM YYYY')) });
                            if (data[i + 1] ? (n.Title != data[i + 1].Title) : true) {
                                self.notifications.push(new ReminderNotification(
                                    n.Title,
                                    (" | Due Date: " + moment(n.DueDate).format('MMM YYYY')),
                                    children
                                ));
                            }
                        }
                    });
                }
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.getPartDetail = function () {
        self.getDailyReminder(self.searchEQDetailId());
        self.getWeeklyReminder(self.searchEQDetailId());
        self.getMonthlyReminder(self.searchEQDetailId());
        self.getYearlyReminder(self.searchEQDetailId());
    };

    self.searchEQDetail = function () {
        if (self.eqDetailList.length == 0) {
            $.ajax({
                type: "GET",
                url: urlPath + "/api/masterSetting/eqDetailLookup/null",
                success: function (data) {

                    self.eqDetailList = ko.utils.arrayMap(data, function (item) {
                        return {
                            id: item.id,
                            text: item.equipmentCode + " | " + item.equipmentName
                        };
                    });

                    $("#searchEqDetail").select2({
                        placeholder: 'Search by Equipment Code...',
                        data: self.eqDetailList
                    });

                    $("#searchEqDetail").val(self.searchEQDetailId()).change();

                },
                error: function (xhr) {
                    alert(xhr.responseText);
                }
            });
        }
        else {
            $("#searchEqDetail").select2({
                placeholder: 'Search by Equipment Code...',
                data: self.eqDetailList
            });

            $("#searchEqDetail").val(self.searchEQDetailId()).change();
        }
    };

    self.clearSearchEQDetail = function () {
        $("#searchEqDetail").val(0).change();
    };

    self.getDailyReminderNotification = function () {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetDailyReminderNotification/",
            success: function (data) {
                var rows;
                self.dailyNotifications([]);
                self.dailyNotifications(rows = ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.EquipmentName, item.TagNumber, item.PartName, item.LocationName);
                }));
                self.totalDaily(rows.length);
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.getWeeklyReminderNotification = function () {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetWeeklyReminderNotification/",
            success: function (data) {
                var rows;
                self.weeklyNotifications([]);
                self.weeklyNotifications(rows = ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.EquipmentName, item.TagNumber, item.PartName, item.LocationName);
                }));
                self.totalWeekly(rows.length);
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.getMonthlyReminderNotification = function () {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetMonthlyReminderNotification/",
            success: function (data) {
                var rows;
                self.monthlyNotifications([]);
                self.monthlyNotifications(rows = ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.EquipmentName, item.TagNumber, item.PartName, item.LocationName);
                }));
                self.totalMonthly(rows.length);
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.getYearlyReminderNotificationNotification = function () {
        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetYearlyReminderNotification/",
            success: function (data) {
                var rowsYearly;
                self.yearlyNotifications([]);
                self.yearlyNotifications(rowsYearly = ko.utils.arrayMap(data, function (item) {
                    return new PartReminder(item.EquipmentName, item.TagNumber, item.PartName, item.LocationName);
                }));
                self.totalYearly(rowsYearly.length);
            },
            error: function (xhr) {
                //alert(xhr.responseText);
            }
        });
    };

    self.add = function () {
        $("#insertModal").modal("show");
        self.newData(new Process(0, 0, '', '', today.substring(0, 7), today, 'user'));
    };

    self.edit = function (data) {
        $("#insertModal").modal("show");
        self.newData(new Process(data.IdReminder(), data.IdEquipmentDetail(), data.Title(), data.Description(), data.DueDate(), data.CreatedDateUtc(), data.CreatedBy()));
    };

    self.cancelAdd = function () {
        self.newData(new Process(0, 0, '', '', today.substring(0, 7), today, 'user'));
        $("#insertModal").modal("hide");
    };

    self.save = function (data) {
        var title = ko.utils.arrayFirst(self.equipmentDetails(), function (item) {
            return item.id() == data.IdEquipmentDetail();
        });

        data.Title(title.equipmentName());

        var d = ko.toJSON(data);
        if (data.IdReminder() > 0) {
            $.ajax({
                url: urlPath + "/api/Reminder/UpdateReminder/",
                type: "POST",
                data: d,
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    alert("Data successfully saved");
                    location.reload();
                },
                error: function (xhr) {
                    alert("Error: " + xhr.responseJSON.Message);
                }
            });

        }
        else {
            $.ajax({
                url: urlPath + "/api/Reminder/CreateReminder/",
                type: "PUT",
                data: d,
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    alert(response);
                    location.reload();
                },
                error: function (xhr) {
                    alert("Error: " + xhr.responseJSON.Message);
                }
            });
        }
    };


    self.getTotalReminder = function () {

        $.ajax({
            type: "GET",
            url: urlPath + "/api/Reminder/GetTotalReminder?q=" + today
        }).done(function (data) {
            var rows;

            rows = ko.utils.arrayMap(data, function (item) {
                return new totalData(item.TotalReminderData)
            });

            self.totalReminder(rows);
        }).error(function (xhr) {
            var jsonResponse = ko.utils.parseJson(xhr.responseText);
            $("#messages").removeClass("hidden");
            $("#errorMessage").html(jsonResponse.message);
        });
    };

    self.getReminderSetting();
    self.searchEQDetail();
    self.getEquipmentDetail();
    self.getTotalReminder();
    self.getNotifications();
    self.getDailyReminderNotification();
    self.getWeeklyReminderNotification();
    self.getMonthlyReminderNotification();
    self.getYearlyReminderNotificationNotification();
};

var viewModel = new ViewModel();
ko.applyBindings(viewModel);

$(document).ready(function () {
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
    }

    $('#tableReport').DataTable({
        initComplete: function () {
            this.api().columns([]).every(function (i) {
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

    
});