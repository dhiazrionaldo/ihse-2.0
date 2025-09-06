var viewModel;

function ViewModel() {
    var self;
    self = this;
    var urlPath = window.location.origin;

    function HumanReadinessLevel(id, level, threshold, colorMain, colorSub, edit) {
        var self;

        self = this;
        self.id = ko.observable(id);
        self.level = ko.observable(level);
        self.threshold = ko.observable(threshold);
        self.colorMain = ko.observable(colorMain);
        self.colorSub = ko.observable(colorSub);
        self.edit = ko.observable(edit);
    }

    self.list = ko.observableArray([]);

    self.getListLevel = function () {
        $.ajax({
            url: urlPath + "/api/masterSetting/GetHumanReadinessLevel/" ,
            type: "GET",
            success: function (data) {

                self.list(ko.utils.arrayMap(data, function (h) {
                    return new HumanReadinessLevel(h.Id, h.Level, h.Threshold, h.ColorMain, h.ColorSub, false);
                }));
             
            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    };

    self.editLevel = function (data) {
        data.edit(!data.edit());
    };   


    self.saveLevel = function (data) {
        if (data.id()) {
            var d = ko.toJSON(data);
            $.ajax({
                url: urlPath + "/api/masterSetting/UpdateHumanReadinessLevel/",
                type: "POST",
                data: d,
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    if (response == 404) {
                        alert("Update Failed, Please Check Data");
                    }
                    else {
                        alert("success");
                    }
                    data.edit(false);

                },
                error: function (xhr) {
                    alert(xhr.responseText);
                }
            });
        }        
    };

    self.getListLevel();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('HumanReadinessLevel'));

$(document).ready(function () {
    
});