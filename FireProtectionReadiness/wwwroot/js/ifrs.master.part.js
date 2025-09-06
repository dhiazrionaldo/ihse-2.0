
var masterequipmentViewModel, eqDetailLookupViewModel;

function PartDetail(id, partName, weight, tagNumber, equipmentName, isCount, isCritical, modifiedDate, modifiedBy, terminalId, isDaily, isWeekly, isMonthly, isYearly) {
	var self;

	self = this;
	self.id = ko.observable(id);
	self.partName = ko.observable(partName);
	self.weight = ko.observable(weight);
	self.tagNumber = ko.observable(tagNumber);
	self.equipmentName = ko.observable(equipmentName);
	self.isCount = ko.observable(isCount);
	self.isCritical = ko.observable(isCritical);
	self.modifiedDate = ko.observable(modifiedDate);
	self.modifiedBy = ko.observable(modifiedBy);
	self.terminalId = ko.observable(terminalId);
	self.isDaily = ko.observable(isDaily);
	self.isWeekly = ko.observable(isWeekly);
	self.isMonthly = ko.observable(isMonthly);
	self.isYearly = ko.observable(isYearly);
}

function MasterEquipmentViewModel() {
	var self;
	self = this;
	var urlPath = window.location.origin;
	self.keyword = ko.observable(null);
	self.searchEQDetailId = ko.observable(0);
	self.searchLocationId = ko.observable(0);
	self.newData = ko.observable(new PartDetail(0, "", 0, "", "", false, false, "", "", 1, false, false, false, false));

	self.partDetails = ko.observableArray([]);
	self.eqList = [];
	self.eqDetailList = [];
	self.locationList = [];

	self.getPartDetail = function () {
		$.ajax({
			
			url: urlPath + "/api/masterSetting/getPart/" + self.searchEQDetailId() + "/" + self.searchLocationId() + "/" + (self.keyword() ? self.keyword() : "null"),
			type: "GET",
			success: function (data) {
				if ($.fn.dataTable.isDataTable('#PartEquipmentMasterTable')) {
					var table = $('#PartEquipmentMasterTable').DataTable();
					table.destroy();
					$("#PartEquipmentMasterTable")[0].tBodies[0].innerHTML = ("");
				}

				self.partDetails(ko.utils.arrayMap(data, function (prt) {
					return new PartDetail(prt.id, prt.partName, prt.weight, prt.tagNumber, prt.equipmentName, prt.isCount, prt.isCritical, prt.modifiedDate, prt.modifiedBy, prt.terminalId, prt.isDaily, prt.isWeekly, prt.isMonthly, prt.isYearly)
				}));

				if (!$.fn.dataTable.isDataTable('#PartEquipmentMasterTable')) {
					$('#PartEquipmentMasterTable').DataTable({
						responsive: true,
						"scrollY": "500px",
						"paging": false,
						"searching": false,
						"order": [[2, "desc"], [0, "asc"]]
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

	self.cancelAdd = function () {
		self.newData(new PartDetail(0, "", 0, "", "", false, false, "", 1, false, false, false, false, false));
		$("#insertModal").modal("hide");
	};

    self.selectedData = ko.observable(null);

    self.selectData = function (data) {
        self.selectedData = data.id();
        $("#deleteModal").modal();
    };

	self.deletePart = function (data) {
			$.ajax({
                url: urlPath + "/api/masterSetting/deleteEQPart/" + self.selectedData,
				type: "DELETE",
				success: function (response) {
					alert("success");
					self.getPartDetail();
				},
				error: function (xhr) {
					alert("Error: " + xhr.responseJSON.message);
				}
			});
		
	};

	self.save = function (data) {
		var d = ko.toJSON(data);
		if (data.id() > 0) {
			$.ajax({
				url: urlPath + "/api/masterSetting/updatePart/",
				type: "POST",
				data: d,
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
		else {
			$.ajax({
				url: urlPath + "/api/masterSetting/insertPart/",
				type: "POST",
				data: d,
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

	self.add = function () {
		$("#insertModal").modal("show");
		self.newData(new PartDetail(0, "", 0, "", "", false, false, "", "", 1, false, false, false, false));
		self.searchEQList();
	};

	self.edit = function (data) {
		$("#insertModal").modal("show");
		var tagNumber = data.tagNumber();
		self.newData(new PartDetail(data.id(), data.partName(), data.weight(), tagNumber, data.equipmentName(), data.isCount(), data.isCritical(), data.modifiedDate(), data.modifiedBy(), data.terminalId(), data.isDaily(), data.isWeekly(), data.isMonthly(), data.isYearly() ));
		self.searchEQList(tagNumber);
	};

	self.searchEQList = function (tagNumber) {
		if (self.eqList.length == 0) {
			$.ajax({
				type: "GET",
				url: urlPath + "/api/masterSetting/eQListLookUp/null",
				success: function (data) {

					self.eqList = ko.utils.arrayMap(data, function (item) {
						return {
							id: item.tagNumber,
							text: item.tagNumber + " | " + item.equipmentName							
						};
					});

					$("#searchTagNumber").select2({
						placeholder: 'Search Equipment List...',
						data: self.eqList,
						dropdownParent: $('#insertModal')
					});

					$("#searchTagNumber").val(tagNumber).change();
				},
				error: function (xhr) {
					alert(xhr.responseText);
				}
			});
		}
		else {
			$("#searchTagNumber").select2({
				placeholder: 'Select Equipment List...',
				data: self.eqList,
				dropdownParent: $('#insertModal')
			});

			$("#searchTagNumber").val(tagNumber).change();
		}
	};

	self.searchLocation = function () {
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
			$("#searchLocation").select2({
				placeholder: 'Search By Location...',
				data: self.locationList
			});

			$("#searchLocation").val(self.searchLocationId()).change();
		}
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

	self.clearSearchLocation = function () {
		$("#searchLocation").val(0).change();
	};

	self.searchEQDetail();
	self.searchLocation();
}

masterequipmentViewModel = new MasterEquipmentViewModel();
ko.applyBindings(masterequipmentViewModel, document.getElementById('masterequipment'));


