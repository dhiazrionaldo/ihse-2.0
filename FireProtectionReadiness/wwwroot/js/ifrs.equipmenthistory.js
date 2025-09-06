
var historyequipmentViewModel;

function getUrlParameter(sParam) {
	var sPageURL = window.location.search.substring(1),
		sURLVariables = sPageURL.split('&'),
		sParameterName,
		i;

	for (i = 0; i < sURLVariables.length; i++) {
		sParameterName = sURLVariables[i].split('=');

		if (sParameterName[0] === sParam) {
			return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
		}
	}
};

var tagNumber = getUrlParameter('tagNumber');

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

function HistoryEquipmentViewModel() {
	var self;
	self = this;
	var urlPath = window.location.origin;

	function EquipmentDetail(id, equipmentCode, equipmentName, tagNumber, totalScore, remark, modifiedBy, modifiedDate) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.equipmentCode = ko.observable(equipmentCode);
		self.equipmentName = ko.observable(equipmentName);
		self.tagNumber = ko.observable(tagNumber);
		self.totalScore = ko.observable(totalScore);
		self.remark = ko.observable(remark);
		self.modifiedBy = ko.observable(modifiedBy);
		self.modifiedDate = ko.observable(modifiedDate);
		self.isShow = ko.observable(false);
	}

	function EquipmentPart(id, partName, score, totalScore, remark, modifiedBy, modifiedDate) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.partName = ko.observable(partName);
		self.score = ko.observable(score);
		self.totalScore = ko.observable(totalScore);
		self.remark = ko.observable(remark);
		self.modifiedBy = ko.observable(modifiedBy);
		self.modifiedDate = ko.observable(modifiedDate);
	}

	function InspectionEquipmentTable(id, eqlistId, partId, partName, weight, score, totalScore, remark, createdDate, createdBy, modifiedDate, modifiedBy, equipmentName, locationId, locationName, subLocation, tagNumber) {
		var self;
		self = this;
		self.id = ko.observable(id);
		self.eqlistId = ko.observable(eqlistId);
		self.partId = ko.observable(partId);
		self.partName = ko.observable(partName);
		self.weight = ko.observable(weight);
		self.score = ko.observable(score);
		self.totalScore = ko.observable(totalScore);
		self.remark = ko.observable(remark);
		self.createdDate = ko.observable(createdDate);
		self.createdBy = ko.observable(createdBy);
		self.modifiedDate = ko.observable(modifiedDate);
		self.modifiedBy = ko.observable(modifiedBy);
		self.equipmentName = ko.observable(equipmentName);
		self.locationId = ko.observable(locationId);
		self.locationName = ko.observable(locationName);
		self.subLocation = ko.observable(subLocation);
		self.tagNumber = ko.observable(tagNumber);
	}

	self.tagNumber = ko.observable(encodeURIComponent(tagNumber));
	self.equipmentDetailList = ko.observableArray([]);
	self.equipmentDetails = ko.observableArray([]);
	self.rowDetails = ko.observableArray([]);
	self.multiplier = ko.observable();
    self.url = ko.observable("/Home/GenerateFireEquipmentReport?tagNumber=" + encodeURIComponent(tagNumber));


	self.getEquipmentDetail = function () {
		$.ajax({
            url: urlPath + "/api/FireEquipment/GetFireEquipmentDetailHistory/" + encodeURIComponent(self.tagNumber()),
			type: "GET",
			success: function (data) {
				var eqDetail;
				eqDetail = ko.utils.arrayMap(data, function (eq) {
					return new EquipmentDetail(eq.id, eq.equipmentCode, eq.equipmentName, eq.tagNumber, eq.totalScore, eq.remark, eq.modifiedBy, moment(new Date(eq.modifiedDate)).format("YYYY-MM-DD"), false);
				});
				self.equipmentDetails(eqDetail);
			},
			error: function (xhr) {
				console.log(xhr.responseText);
			}
		});
	};

	self.search = function () {
		self.getEquipmentDetail();
        self.url("/Home/GenerateFireEquipmentReport?tagNumber=" + encodeURIComponent(self.tagNumber()));
	}

	self.getChild = function (data) {
		$.ajax({
            url: urlPath + "/api/FireEquipment/GetFireEquipmentPartHistory/" + data.id() + "/" + encodeURIComponent(data.tagNumber()),
			success: function (data) {
				childData = ko.utils.arrayMap(data, function (item) {
					return new EquipmentPart(item.id, item.partName, item.score, item.totalScore, item.remark, item.modifiedBy, moment(new Date(item.modifiedDate)).format("YYYY-MM-DD"));
				});
				self.rowDetails(childData);
			},
			error: function (xhr) {
				console.log(xhr.responseText);
			}
		});
	};

	$('#tblHumanReadiness tbody').on('click', 'td a', function () {
		var $row = $(this).closest("tr").off("mousedown");
		var $inputQty = $row.find("input").val();
		var equipmentCode = $row.find("#equipmentCode").text();

		$.ajax({
			url: urlPath + "/api/FireEquipment/GetFireEquipmentPrintData/" + equipmentCode,
			type: "GET",
			success: function (data) {
				self.equipmentDetailList.removeAll();
				for (i = 1; i <= $inputQty; i++) {
					var formattedEquipmentDate = new Date(data[0].ModifiedDate);
					const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
					let formattedDate = formattedEquipmentDate.getDate() + "-" + months[formattedEquipmentDate.getMonth()] + "-" + formattedEquipmentDate.getFullYear();

					self.equipmentDetailList.push(new InspectionEquipmentTable(0, data[0].EqlistId, data[0].PartId, "", 0, data[0].Score, data[0].TotalScore, "", data[0].CreatedDate, data[0].CreatedBy, formattedDate, data[0].ModifiedBy,
						data[0].EquipmentName, data[0].LocationID, data[0].LocationName, data[0].SubLocation, data[0].TagNumber));
				}
				$(".print-only").printThis({
					loadCSS: window.location.origin + '/css/site.css'
				});
			},
			error: function (xhr) {
				console.log(xhr);
			}
		});
	});

	self.showDetail = function (data) {
		self.rowDetails.removeAll();
		if (!!data.isShow()) {
			data.isShow(false);
		} else {
			if (self.equipmentDetails().length > 0) {
				$.each(self.equipmentDetails(), function (index, item) {
					item.isShow(false);
				});
			}
			self.getChild(data);
			data.isShow(true);
		}
	};

	self.getEquipmentDetail();

}

historyequipmentViewModel = new HistoryEquipmentViewModel();
ko.applyBindings(historyequipmentViewModel, document.getElementById('historyequipment'));
