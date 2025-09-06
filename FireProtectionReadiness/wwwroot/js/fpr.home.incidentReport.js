$("#print").on("click", function () {
    window.print();
});
var urlPath = window.location.origin;

var viewModel;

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

function IncidentReport(Id, NoPek, Title, Description, Function, Date, Section, FileName) {
    var self;
    self = this;

    self.Id = ko.observable(Id);
    self.NoPek = ko.observable(NoPek);
    self.Title = ko.observable(Title);
    self.Description = ko.observable(Description);
    self.Function = ko.observable(Function);
    self.Date = ko.observable(Date);
    self.Section = ko.observable(Section);
    self.FileName = ko.observable(FileName);


}

function IncidentReportbyId(Id, NoPek, Title, Description, Function, Date, Section, FileName) {
    var self;
    self = this;
    self.Id = ko.observable(ko.utils.unwrapObservable(Id));
    self.NoPek = ko.observable(ko.utils.unwrapObservable(NoPek));
    self.Title = ko.observable(ko.utils.unwrapObservable(Title));
    self.Description = ko.observable(ko.utils.unwrapObservable(Description));
    self.Function = ko.observable(ko.utils.unwrapObservable(Function));
    self.Date = ko.observable(ko.utils.unwrapObservable(Date).substring(0, 10));
    self.Section = ko.observable(ko.utils.unwrapObservable(Section));
    self.FileName = ko.observable(ko.utils.unwrapObservable(FileName));

}

function getGambar(id) {
    var link = '/Home/GetFileIncidentReport/' + id;
    document.getElementById("gambar").src = link;
}
function ViewModel() {
    var self;

    self = this;
    self.getIncidentReportList = ko.observableArray([]);
    self.getIncidentReportbyIdList = ko.observableArray([]);
    self.Id = ko.observable();
    self.NoPekAdd = ko.observable();
    self.TitleAdd = ko.observable();
    self.DescriptionAdd = ko.observable();
    self.FunctionAdd = ko.observable();
    self.DateAdd = ko.observable();
    self.SectionAdd = ko.observable();
    self.OriginalIncidentInstance = ko.observable();
    self.incidentBeingEdited = ko.observable();
    self.incidentBeingPreview = ko.observable();
    self.IdPreview = ko.observable();
    self.image = ko.observable();

    self.getIncidentReport = function () {

        $.ajax({
            type: "GET",
            url: urlPath + "/api/IncidentReport/GetAllIncidentReport",
            async: false
        }).done(function (data) {
            var rows;
            self.getIncidentReportList([]);
            self.getIncidentReportList(ko.utils.arrayMap(data, function (item) {
                return new IncidentReport(item.Id, item.NoPek, item.Title, item.Description, item.Function,
                    item.Date, item.Section, item.FileName);
            }));
        }).error(function (xhr) {
            alert(xhr.responseText);
        });
    };

    self.EditIncident = function (incident) {
        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalIncidentInstance(incident);

        // Copy the user data into a new instance for editing
        self.incidentBeingEdited(new IncidentReportbyId(incident.Id, incident.NoPek, incident.Title, incident.Description,
            incident.Function, incident.Date, incident.Section, incident.FileName));
    };

    self.DeleteIncident = function (IncidentReportbyId) {
        if (!IncidentReportbyId) {
            return false;
        }

        var title = ko.utils.unwrapObservable(ko.utils.unwrapObservable(IncidentReportbyId).Title);

        if (confirm('Are you sure that you want to delete ' + title + '?')) {
            //var value = document.getElementById("IdDataTable").value;
            $.ajax({
                type: "POST",
                url: urlPath + "/api/IncidentReport/DeleteIncidentReport?id=" + IncidentReportbyId.Id()

            }).done(function () {
                location.reload();
            }).error(function (xhr) {
                var jsonResponse = ko.utils.parseJson(xhr.responseText);
                $("#messages").removeClass("hidden");
                // $("#errorMessage").html(jsonResponse.message);
            });
        }
    };

    self.PreviewIncident = function (incident) {

        // Keep a copy of the original instance so we don't modify it's values in the editor
        self.OriginalIncidentInstance(incident);

        // Copy the user data into a new instance for editing
        self.incidentBeingPreview(new IncidentReportbyId(incident.Id, incident.NoPek, incident.Title, incident.Description,
            incident.Function, incident.Date, incident.Section, incident.FileName));

        var Idpreview = document.getElementById("IdPreview").value;
        getGambar(Idpreview);
    };

    self.getFile = function () {
        var Id = document.getElementById("IdPreview").value;
        window.location = urlPath + "/Home/GetFileIncidentReport?id=" + Id;
        $('#modalPreview').modal('hide');
    }

    self.saveIncident = function () {

        var Id = document.getElementById("idEdit").value;
        var NoPek = document.getElementById("noPekEdit").value;
        var Title = document.getElementById("titleEdit").value;
        var Function = document.getElementById("functionEdit").value;
        var Section = document.getElementById("sectionEdit").value;
        var Date = document.getElementById("dateEdit").value;
        var Description = document.getElementById("descriptionEdit").value;

        var fd = new FormData();
        if (!$("#postedFileEdit")[0].files[0]) {
            alert("Please choose a file");
            return;
        }
        fd.append('FilePath', $("#postedFileEdit")[0].files[0]);
        fd.append('Id', Id);
        fd.append('NoPek', NoPek);
        fd.append('Title', Title);
        fd.append('Function', Function);
        fd.append('Section', Section);
        fd.append('Date', Date);
        fd.append('Description', Description);

        $('#loading').show();

        $.ajax({
            url: urlPath + "/api/IncidentReport/EditIncidentReport/",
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
        var fd = new FormData();
        if (!$("#postedFile")[0].files[0]) {
            alert("Please choose a file");
            return;
        }
        fd.append('FilePath', $("#postedFile")[0].files[0]);
        fd.append('NoPek', self.NoPekAdd());
        fd.append('Title', self.TitleAdd());
        fd.append('Function', self.FunctionAdd());
        fd.append('Section', self.SectionAdd());
        fd.append('Date', self.DateAdd());
        fd.append('Description', self.DescriptionAdd());

        $('#loading').show();

        $.ajax({
            url: urlPath + "/api/IncidentReport/UploadIncidentReprt/",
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


	self.getIncidentReport();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('incidentReport'));

$(document).ready(function () {
	$('#tableIncidentReport').DataTable({
        initComplete: function () {
            this.api().columns([0,1,2,3,4,5,6]).every(function (i) {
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

                //column.data().unique().sort().each(function (d) {
                //    t = d;
                //    select.append('<option value="' + t.replace(/(<([^>]+)>)/ig, "") + '">' + t + '</option>');
                //});
            });
        },
		"ordering": true,
		"scrollY": "200px",
		"scrollCollapse": true,
		"scrollX": "true"
    });
});
