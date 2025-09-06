
(function () {
	var equipmentlistViewModel, equipmentDetailViewModel,locationViewModel;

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

function EquipmentList(id, tagNumber, locationId, locationName, subLocation, equipmentNumber, isUnique, eqDetailId, equipmentCode, modifiedDate, modifiedBy, terminalId) {
	var self;

	self = this;
	self.id = ko.observable(id);
    self.tagNumber = ko.observable(tagNumber);
    self.equipmentName = ko.observable();
	self.locationId = ko.observable(locationId);
	self.locationName = ko.observable(locationName);
	self.subLocation = ko.observable(subLocation);
	self.equipmentNumber = ko.observable(equipmentNumber);
	self.eqDetailId = ko.observable(eqDetailId);
	self.equipmentCode = ko.observable(equipmentCode);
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

function EquipmentListTotalWeight(tagNumber, totalWeight) {
	var self;
	self = this;
	self.tagNumber = ko.observable(tagNumber);
	self.totalWeight = ko.observable(totalWeight);
}

function EquipmentListViewModel() {
    var self;
    self = this;
	
	self.keyword = ko.observable(null);
	self.searchEQDetailId = ko.observable(0);
	self.searchLocationId = ko.observable(0);
    self.detailID = ko.observable(null);
    self.detailTagNumber = ko.observable(null);
	self.newData = ko.observable(new EquipmentList(0, "", 0, "", "", "", false, 0, "", "", ""));

	self.equipmentLists = ko.observableArray([]);
	self.equipmentListTotalWeight = ko.observableArray([]);
	self.equipmentListDetail = ko.observableArray([]);
	self.locationList = [];
	self.equipmentDetailList = [];

	self.getEquipmentList = function () {
		$.ajax({
			url: urlPath + "/api/masterSetting/getEQList/" + self.searchEQDetailId() + "/" + self.searchLocationId() + "/" + (encodeURIComponent(self.keyword()) ? encodeURIComponent(self.keyword()) : "null"),
			type: "GET",
			success: function (data) {
				if ($.fn.dataTable.isDataTable('#report')) {
					var table = $('#report').DataTable();
					table.destroy();
					$("#report")[0].tBodies[0].innerHTML = ("");
				}

				self.equipmentLists(ko.utils.arrayMap(data, function (eql) {
					return new EquipmentList(
						eql.id,
						eql.tagNumber,
                        eql.locationId,
						eql.locationName,
						eql.subLocation,
						eql.equipmentNumber,
						eql.isUnique,
                        eql.eqDetailId,
						eql.equipmentCode,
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

	self.saveEquipmentList = function (data) {

		var file = $("#postedFile")[0].files[0];
		if (!file) {
			var d = ko.toJSON(data);
			if (data.id() == 0) {

				$.ajax({
					url: urlPath + "/api/masterSetting/insertEQList/",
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
					url: urlPath + "/api/masterSetting/updateEQList/",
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
		fd.append('EqNumber', data.equipmentNumber());
		fd.append('IsUnique', data.isUnique() || false);
		fd.append('EqDetailId', data.eqDetailId());

		console.log(fd);
		$.ajax({	
			url: urlPath + "/api/MasterSetting/UploadEqList/",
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
		self.newData(new EquipmentList(0, "", 0, "", "", "", false, 0, "", "", ""));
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
            url: urlPath + "/api/masterSetting/deleteEQList/" + self.selectedData,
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
		self.newData(new EquipmentList(0, "", 0, "", "", "", false, 0, "", "", ""));
		self.searchLocation();
		self.searchEqDetail();
	};

	self.edit = function (data) {
		$("#insertModal").modal("show");
		var locationId = parseInt(data.locationId());
		var eqDetailId = parseInt(data.eqDetailId());
		self.newData(new EquipmentList(data.id(), data.tagNumber(), locationId, data.locationName(), data.subLocation(), data.equipmentNumber(), data.isUnique(), eqDetailId, data.equipmentCode(), data.modifiedDate(), data.modifiedBy()));		
		self.searchLocation(locationId);
		self.searchEqDetail(eqDetailId);
	};

	self.getEquipmentListTotalWeight = function () {
		$.ajax({
			url: urlPath + "/api/masterSetting/GetEQListTotalWeight/",
			type: "GET",
			success: function (data) {
				self.equipmentListTotalWeight(ko.utils.arrayMap(data, function (eqtw) {
					return new EquipmentListTotalWeight(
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
		self.getEquipmentListDetail();
	};

	self.getEquipmentListDetail = function () {
		$.ajax({
			type: "GET",
			async: false,
			url: urlPath + "/api/masterSetting/getEQListDetail/" + self.detailID(),
			success: function (data) {
				self.equipmentListDetail(ko.utils.arrayMap(data, function (eld) {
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

	self.searchEqDetail = function (eqDetailId) {
		if (self.equipmentDetailList.length == 0) {
			$.ajax({
				type: "GET",
				url: urlPath + "/api/masterSetting/eqDetailLookup/null",
				success: function (data) {

					self.equipmentDetailList = ko.utils.arrayMap(data, function (item) {						
						return {
							id: item.id,
							text: item.equipmentCode + " | " + item.equipmentName
						};
					});

					$("#searchEqDetail").select2({
						placeholder: 'Select Equipment Code...',
						data: self.equipmentDetailList
					});

					$("#searchEqDetail").val(self.searchEQDetailId()).change();

				},
				error: function (xhr) {
					alert(xhr.responseText);
				}
			});
		}
		else {
			$("#selectEqDetail").select2({
				placeholder: 'Select Equipment Code...',
				data: self.equipmentDetailList,
				dropdownParent: $('#insertModal')
			});

			$("#selectEqDetail").val(eqDetailId).change();
        }
	};

	self.clearSearchLocation = function () {
		$("#searchLocation").val(0).change();
	};

	self.clearSearchEQDetail = function () {
		$("#searchEqDetail").val(0).change();
	};

	self.getEquipmentListTotalWeight();
	self.searchLocation();
	self.searchEqDetail();
}

equipmentlistViewModel = new EquipmentListViewModel();
ko.applyBindings(equipmentlistViewModel, document.getElementById('masterequipmentlist'));

}())