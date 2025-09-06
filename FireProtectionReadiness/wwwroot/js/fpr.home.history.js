var urlPath = window.location.origin;

function ViewModel() {
    var urlPath = window.location.origin;

	function FireHumanList(id, nip, name, position, phoneNumber, isAvailable, remark, modifiedDate, modifiedBy) {
		var self = this;
		self.id = ko.observable(id);
		self.nip = ko.observable(nip);
		self.name = ko.observable(name);
		self.position = ko.observable(position);
		self.phoneNumber = ko.observable(phoneNumber);
		self.isAvailable = ko.observable(isAvailable);
		self.remark = ko.observable(remark);
		self.modifiedDate = ko.observable(modifiedDate);
		self.modifiedBy = ko.observable(modifiedBy);
		self.fireman = ko.observable("Fireman");
    }

    var self = this;
    self.list = ko.observableArray([]);

    self.getData = function () {
        $.ajax({
            url: "/api/human/getHumanReadiness/",
            type: "GET",
            async: false,
            success: function (data) {
                self.list([]);
                self.list(ko.utils.arrayMap(data, function (l) {
					return new FireHumanList(l.Id, l.NIP, l.Name, l.Position, l.PhoneNumber, l.IsAvailable, l.Remark, moment(new Date(l.ModifiedDate)).format("YYYY-MM-DD"), l.ModifiedBy)
                }));

            },
            error: function (xhr) {
                alert(xhr.responseText);
            }
        });
    }

    self.getData();
}

viewModel = new ViewModel();
ko.applyBindings(viewModel, document.getElementById('table'));

$(document).ready(function () {
	$('#tblHumanReadiness').DataTable({
		initComplete: function () {
			this.api().columns([0, 1, 2, 3, 4, 5, 6, 7, 8]).every(function (i) {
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