
(function () {
	var SCElistViewModel, SCEDetailViewModel,locationViewModel;

ko.extenders.required = function (target, overrideMessage) {
	//add some sub-observables to our observable
	target.hasError = ko.observable();
	target.validationMessage = ko.observable();

	//define a function to do validation
	function validate(newValue) {
		target.hasError(newValue ? false : true);
		target.validationMessage(newValue ? "" : overrideMessage || "This field is required");
	}

	//initial validation
	validate(target());

	//validate whenever the value changes
	target.subscribe(validate);

	//return the original observable
	return target;
};

var urlPath = window.location.origin;

	function SCEList(id, tagNumber, locationId, locationName, subLocation, SCENumber, isUnique, SCEDetailId, SCECode, modifiedDate, modifiedBy, terminalId) {
	var self;

	self = this;
	self.id = ko.observable(id);
    self.tagNumber = ko.observable(tagNumber);
    self.SCEName = ko.observable();
	self.locationId = ko.observable(locationId);
	self.locationName = ko.observable(locationName);
	self.subLocation = ko.observable(subLocation);
	self.SCENumber = ko.observable(SCENumber);
	self.SCEDetailId = ko.observable(SCEDetailId);
	self.SCECode = ko.observable(SCECode);
	self.isUnique = ko.observable(isUnique);
	self.modifiedDate = ko.observable(modifiedDate);
	self.modifiedBy = ko.observable(modifiedBy);
	self.terminalId = ko.observable(terminalId);
}

	function ListDetail(partName, weight, isCount, modifiedDate, modifiedBy) {
	var self;

	self = this;
	//self.id = ko.observable(id);
	self.partName = ko.observable(partName);
	self.weight = ko.observable(weight);
	self.isCount = ko.observable(isCount);
	self.modifiedDate = ko.observable(modifiedDate);
	self.modifiedBy = ko.observable(modifiedBy);
}

function SCEListTotalWeight(tagNumber, totalWeight) {
	var self;
	self = this;
	self.tagNumber = ko.observable(tagNumber);
	self.totalWeight = ko.observable(totalWeight);
}

function SCEListViewModel() {
    var self;
    self = this;
	
	self.keyword = ko.observable(null);
	self.searchSCEDetailId = ko.observable(0);
	self.searchLocationId = ko.observable(0);
    self.detailID = ko.observable(null);
    self.detailTagNumber = ko.observable(null);
	self.newData = ko.observable(new SCEList(0, "", 0, "", "", "", false, 0, "", "", ""));

	self.SCELists = ko.observableArray([]);
	self.SCEListTotalWeight = ko.observableArray([]);
	self.SCEListDetail = ko.observableArray([]);
	self.locationList = [];
	self.SCEDetailList = [];

	self.getSCEList = function () {
		$.ajax({
			url: urlPath + "/api/masterSetting/getSCEList/" + self.searchSCEDetailId() + "/" + self.searchLocationId() + "/" + (encodeURIComponent(self.keyword()) ? encodeURIComponent(self.keyword()) : "null"),
			type: "GET",
			success: function (data) {
				if ($.fn.dataTable.isDataTable('#report')) {
					var table = $('#report').DataTable();
					table.destroy();
					$("#report")[0].tBodies[0].innerHTML = ("");
				}

				self.SCELists(ko.utils.arrayMap(data, function (eql) {
					return new SCEList(
						eql.id,
						eql.tagNumber,
                        eql.locationId,
						eql.locationName,
						eql.subLocation,
						eql.sceNumber,
						eql.isUnique,
                        eql.sceDetailId,
						eql.sceCode,
						eql.modifiedDate,
                        eql.modifiedBy
					)
				}));

				if (!$.fn.dataTable.isDataTable('#report')) {
					$('#report').DataTable({
						"paging": true,
						"searching": false
					});
				}

			},
			error: function (xhr) {
				if (self.keyword = "null") {
					location.reload();
				}
			}
		});
	};

	self.saveSCEList = function (data) {

		var file = $("#postedFile")[0].files[0];
		if (!file) {
			var d = ko.toJSON(data);
			if (data.id() == 0) {

				$.ajax({
					url: urlPath + "/api/masterSetting/insertSCEList/",
					type: "POST",
					data: d,
                    dataType: "json",
                    contentType: "application/json",
					success: function (response) {
						alert("success");
						location.reload();
					},
					error: function (xhr) {
						alert(xhr.responseText);
					}
				});
			}
			else {
				
				$.ajax({
					url: urlPath + "/api/masterSetting/updateSCEList/",
					type: "POST",
					data: d,
                    dataType: "json",
                    contentType: "application/json",
					success: function (response) {
						alert("success");
						location.reload();
					},
					error: function (xhr) {
						alert(xhr.responseText);
					}
				});
			}

			return;
		}

		var fd = new FormData();
		fd.append('FilePath', file);
		fd.append('Id', data.id());
		fd.append('TagNumber', data.tagNumber());
		fd.append('Location', data.locationId());
		fd.append('SubLocation', data.subLocation());
		fd.append('SCENumber', data.SCENumber());
		fd.append('IsUnique', data.isUnique() || false);
		fd.append('SCEDetailId', data.SCEDetailId());

		console.log(fd);
		$.ajax({	
			url: urlPath + "/api/MasterSetting/UploadSCEList/",
			data: fd,
			processData: false,
			contentType: false,
			type: 'POST',
			success: function (data) {
				alert("Success!");
				location.reload();
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});

		
	};

	self.cancelAdd = function () {
		self.newData(new SCEList(0, "", 0, "", "", "", false, 0, "", "", ""));
		$("#insertModal").modal("hide");
	};

    self.selectedData = ko.observable(null);

    self.selectData = function (data) {
		self.selectedData = data.id();
		self.detailTagNumber(data.tagNumber());
        $("#deleteModal").modal('show');
	};

	self.deleteList = function (data) {
        $.ajax({
            url: urlPath + "/api/masterSetting/deleteSCEList/" + self.selectedData,
			type: "DELETE",
			success: function (response) {
				alert("success !");
                location.reload();
			},
			error: function (xhr) {
				alert("Please delete related data first");
			}
		});
	};

	self.add = function () {
		$("#insertModal").modal("show");
		self.newData(new SCEList(0, "", 0, "", "", "", false, 0, "", "", ""));
		self.searchLocation();
		self.searchSCEDetail();
	};

	self.edit = function (data) {
		$("#insertModal").modal("show");
		var locationId = parseInt(data.locationId());
		var SCEDetailId = parseInt(data.SCEDetailId());
		self.newData(new SCEList(data.id(), data.tagNumber(), locationId, data.locationName(), data.subLocation(), data.SCENumber(), data.isUnique(), SCEDetailId, data.SCECode(), data.modifiedDate(), data.modifiedBy()));		
		self.searchLocation(locationId);
		self.searchSCEDetail(SCEDetailId);
	};

	self.getSCEListTotalWeight = function () {
		$.ajax({
			url: urlPath + "/api/masterSetting/GetSCEListTotalWeight/",
			type: "GET",
			success: function (data) {
				self.SCEListTotalWeight(ko.utils.arrayMap(data, function (eqtw) {
					return new SCEListTotalWeight(
						eqtw.tagNumber,
						eqtw.totalWeight
					)
				}));
			},
			error: function (xhr) {
				console.log(xhr);
			}
		});
	};

	self.showDetail = function (data) {
		self.detailID(data.id());
		self.detailTagNumber(data.tagNumber());
		self.getSCEListDetail();
	};

	self.getSCEListDetail = function () {
		$.ajax({
			type: "GET",
			async: false,
			url: urlPath + "/api/masterSetting/getSCEListDetail/" + self.detailID(),
			success: function (data) {
				self.SCEListDetail(ko.utils.arrayMap(data, function (eld) {
					return new ListDetail(
						eld.partName,
						eld.weight,
						eld.isCount,
						eld.modifiedDate,
						eld.modifiedBy
					)
				}));
				$("#detailModal").modal('show');
			},
			error: function (xhr) {
				alert(xhr.responseText);
			}
		});
	}

	self.searchLocation = function (locationId) {
		if (self.locationList.length == 0) {
			$.ajax({
				type: "GET",
				url: urlPath + "/api/masterSetting/getLocation/null",
				success: function (data) {

					self.locationList = ko.utils.arrayMap(data, function (item) {
						return {
							id: item.id,
							text: item.locationCode + " | " + item.locationName
						};
					});

					$("#searchLocation").select2({
						placeholder: 'Search By Location...',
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
			$("#selectLocation").select2({
				placeholder: 'Select Location...',
				data: self.locationList,
				dropdownParent: $('#insertModal')
			});

			$("#selectLocation").val(locationId).change();
        }
	};

	self.searchSCEDetail = function (SCEDetailId) {
		if (self.SCEDetailList.length == 0) {
			$.ajax({
				type: "GET",
				url: urlPath + "/api/masterSetting/SCEDetailLookup/null",
				success: function (data) {

					self.SCEDetailList = ko.utils.arrayMap(data, function (item) {						
						return {
							id: item.id,
							text: item.sceCode + " | " + item.sceName
						};
					});

					$("#searchSCEDetail").select2({
						placeholder: 'Select SECE Code...',
						data: self.SCEDetailList
					});

					$("#searchSCEDetail").val(self.searchSCEDetailId()).change();

				},
				error: function (xhr) {
					alert(xhr.responseText);
				}
			});
		}
		else {
			$("#selectSCEDetail").select2({
				placeholder: 'Select SECE Code...',
				data: self.SCEDetailList,
				dropdownParent: $('#insertModal')
			});

			$("#selectSCEDetail").val(SCEDetailId).change();
        }
	};

	self.clearSearchLocation = function () {
		$("#searchLocation").val(0).change();
	};

	self.clearSearchSCEDetail = function () {
		$("#searchSCEDetail").val(0).change();
	};

	self.getSCEListTotalWeight();
	self.searchLocation();
	self.searchSCEDetail();
}

SCElistViewModel = new SCEListViewModel();
ko.applyBindings(SCElistViewModel, document.getElementById('masterSCElist'));

}())