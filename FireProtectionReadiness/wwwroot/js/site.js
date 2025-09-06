// Write your JavaScript code.
$(document).ready(function () {
    var self;
    self = this;
    var urlPath = window.location.origin;
    function totalData(TotalReminderData) {
        var self;
        self = this;

        self.TotalReminderData = ko.observable(TotalReminderData);
    }

    function ViewModel() {
        var self;

        self = this;
        self.totalReminder = ko.observableArray([]);
        var today = new Date();
        var dd = String(today.getDate()).padStart(2, '0');
        var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
        var yyyy = today.getFullYear();
        today = yyyy + '-' + mm + '-' + dd;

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

        self.getTotalReminder();
    };

    var viewModel = new ViewModel();
    ko.applyBindings(viewModel, document.getElementById('ReminderNotifications'));
});
