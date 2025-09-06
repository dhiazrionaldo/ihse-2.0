



var locationlistViewModel;

function LocationListViewModel() {
	var self;
	self = this;
	var urlPath = window.location.origin;
	self.keyword = ko.observable(null);
	self.rows = ko.observableArray([]);
	self.role = ko.observable(null);

	function LocationList(id, locationName, locationType, locationCode, TerminalId, edit) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.locationName = ko.observable(locationName);
		self.locationType = ko.observable(locationType);
		self.locationCode = ko.observable(locationCode);
		self.newLocationName = ko.observable(null);
		self.newLocationType = ko.observable(null);
		self.newLocationCode = ko.observable(null);
		self.newTerminalId = ko.observable(null);
		self.edit = ko.observable(edit);
	}

	self.locationLists = ko.observableArray([]);

	self.getLocationList = function () {
        $.ajax({
            url: urlPath + "/api/masterSetting/getLocation/" + encodeURIComponent(self.keyword()),
			type: "GET",
			success: function (data) {

				self.locationLists(ko.utils.arrayMap(data, function (loc) {
					return new LocationList(loc.id, loc.locationName, loc.locationType, loc.locationCode, null, null, null, false);
				}));
				$('#example').DataTable({
					searching:false
				});
			},
			error: function (xhr) {
				if (self.keyword = "null") {
					location.reload();
				}
				//alert(xhr.responseText);
			}
		});
	};

	self.editLocation = function (data) {
		if (data.edit()) {
			var d = ko.toJSON(data);
			$.ajax({
				url: urlPath + "/api/masterSetting/updateLocation/",
				type: "POST",
				data: d,
				contentType: "application/json; charset=utf-8",
				success: function (response) {
					if (response == 404 )
					{
						alert("Update Failed, Please Check Data");
					}
					else{
					alert("success");
					}
					data.edit(false);
					$('#editLocation').empty();
					document.getElementById("deleteLocation").disabled = false;
					$('#editLocation').append("<i class='fa fa-pencil'></i>");
				
				},
				error: function (xhr) {
					alert(xhr.responseText);
				}
			});

		}
		else {
			data.edit(true);
			$('#editLocation').empty();
			document.getElementById("deleteLocation").disabled = true;
			$('#editLocation').append("<i class='fa fa-check'></i>");
		}
	};


	self.deleteLocation = function (data) {
		if (data.id()) {

			//data.serviceId()
			$.ajax({
				url: urlPath + "/api/masterSetting/deleteLocation/" + data.id(),
				type: "DELETE",
				success: function (response) {
					alert("success");

					self.locationLists.remove(data);
					location.reload();
				},
				error: function (xhr) {
					alert(xhr.responseText);
				}
			});

		}
		else {
			self.serviceList.remove(data);
		}
	};


	self.saveLocation = function (data) {
		var d = ko.toJSON(data);
			$.ajax({
				url: urlPath + "/api/masterSetting/insertLocation/",
				type: "POST",
				data: d,
				contentType: "application/json; charset=utf-8",
				success: function (response) {
					alert("success");
                    location.reload();
				},
				error: function (xhr) {
					alert(xhr.responseText);
				}
			});
	};

    self.getLocationList();
}

locationlistViewModel = new LocationListViewModel();
ko.applyBindings(locationlistViewModel, document.getElementById('masterlocation'));

$(document).ready(function () {

});