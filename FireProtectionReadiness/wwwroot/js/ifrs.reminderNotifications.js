var self;
self = this;
var urlPath = window.location.origin;

function totalData(TotalReminderData) {
    var self;
    self = this;

    self.TotalReminderData = ko.observable(TotalReminderData);
}

function ReminderNotification(title, tagNumber) {
    var self;

    self = this;
    self.title = ko.observable(title);
    self.tagNumber = ko.observableArray(tagNumber);
}

function ViewModel() {
    var self;

    self = this;

    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();
    today = yyyy + '-' + mm + '-' + dd;
    self.totalReminder = ko.observableArray([]);
    self.notifications = ko.observableArray([]);

    self.getNotifications = function () {
        $.ajax({
            url: urlPath + "/api/reminder/GetReminderNotification",
            type: "GET",
            success: function (data) {
                var compare = '', children = [];
                if (data.length > 0) {
                    ko.utils.arrayForEach(data, function (n, i) {
                        console.log(n.Title);
                        if (compare == n.Title) {
                            children.push({ tagNumber: (" - " + n.TagNumber + " | Last Inspection Date: " + moment(n.LastInspectionDate).format('DD MMM YYYY')) });
                            if (data[i + 1] ? (n.Title != data[i + 1].Title) : true) {
                                self.notifications.push(new ReminderNotification(
                                    (n.Title + " | Due Date: " + moment(n.DueDate).format('DD MMM YYYY')),
                                    children
                                ));
                            }
                        }
                        else {
                            compare = n.Title;
                            children = [];
                            children.push({ tagNumber: (" - " + n.TagNumber + " | Last Inspection Date: " + moment(n.LastInspectionDate).format('DD MMM YYYY')) });
                            if (data[i + 1] ? (n.Title != data[i + 1].Title) : true) {
                                self.notifications.push(new ReminderNotification(
                                    (n.Title + " | Due Date: " + moment(n.DueDate).format('DD MMM YYYY')),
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
            console.log(rows);
        }).error(function (xhr) {
            var jsonResponse = ko.utils.parseJson(xhr.responseText);
            $("#messages").removeClass("hidden");
            $("#errorMessage").html(jsonResponse.message);
        });
    };

    self.getNotifications();
    self.getTotalReminder();
};
var viewModel = new ViewModel();

ko.applyBindings(viewModel);
