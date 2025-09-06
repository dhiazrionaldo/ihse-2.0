
var historySCEViewModel;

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

function HistorySCEViewModel() {
	var self;
	self = this;
	var urlPath = window.location.origin;

	function SCEDetail(id, SCECode, SCEName, tagNumber, totalScore, remark, modifiedBy, modifiedDate) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.SCECode = ko.observable(SCECode);
		self.SCEName = ko.observable(SCEName);
		self.tagNumber = ko.observable(tagNumber);
		self.totalScore = ko.observable(totalScore);
		self.remark = ko.observable(remark);
		self.modifiedBy = ko.observable(modifiedBy);
		self.modifiedDate = ko.observable(modifiedDate);
		self.isShow = ko.observable(false);
	}

	function SCEPart(id, scePartName, score, totalScore, remark, modifiedBy, modifiedDate) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.scePartName = ko.observable(scePartName);
		self.score = ko.observable(score);
		self.totalScore = ko.observable(totalScore);
		self.remark = ko.observable(remark);
		self.modifiedBy = ko.observable(modifiedBy);
		self.modifiedDate = ko.observable(modifiedDate);
	}

	function InspectionSCETable(id, SCElistId, partId, partName, weight, score, totalScore, remark, createdDate, createdBy, modifiedDate, modifiedBy, SCEName, locationId, locationName, subLocation, tagNumber) {
		var self;
		self = this;
		self.id = ko.observable(id);
		self.SCElistId = ko.observable(SCElistId);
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
		self.SCEName = ko.observable(SCEName);
		self.locationId = ko.observable(locationId);
		self.locationName = ko.observable(locationName);
		self.subLocation = ko.observable(subLocation);
		self.tagNumber = ko.observable(tagNumber);
	}

	self.tagNumber = ko.observable(encodeURIComponent(tagNumber));
	self.SCEDetailList = ko.observableArray([]);
	self.SCEDetails = ko.observableArray([]);
	self.rowDetails = ko.observableArray([]);
	self.multiplier = ko.observable();
	self.url = ko.observable("/Home/GenerateSCEEquipmentReport?tagNumber=" + encodeURIComponent(tagNumber));


	self.getSCEDetail = function () {
		$.ajax({
			url: urlPath + "/api/SCEEquipment/GetSCEEquipmentDetailHistory/" + encodeURIComponent(self.tagNumber()),
			type: "GET",
			success: function (data) {
				var sceDetail;
				sceDetail = ko.utils.arrayMap(data, function (eq) {
					return new SCEDetail(eq.id, eq.sceCode, eq.sceName, eq.tagNumber, eq.totalScore, eq.remark, eq.modifiedBy, moment(new Date(eq.modifiedDate)).format("YYYY-MM-DD"), false);
				});
				self.SCEDetails(sceDetail);
			},
			error: function (xhr) {
				console.log(xhr.responseText);
			}
		});
	};

	self.search = function () {
		self.getSCEDetail();
		self.url("/Home/GenerateSCEEquipmentReport?tagNumber=" + encodeURIComponent(self.tagNumber()));
	}

	self.getChild = function (data) {
		$.ajax({
			url: urlPath + "/api/SCEEquipment/GetSCEEquipmentPartHistory/" + data.id() + "/" + encodeURIComponent(data.tagNumber()),
			success: function (data) {
				childData = ko.utils.arrayMap(data, function (item) {
					return new SCEPart(item.id, item.scePartName, item.score, item.totalScore, item.remark, item.modifiedBy, moment(new Date(item.modifiedDate)).format("YYYY-MM-DD"));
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
		var SCECode = $row.find("#SCECode").text();

		$.ajax({
			url: urlPath + "/api/SCEEquipment/GetSCEEquipmentPrintData/" + SCECode,
			type: "GET",
			success: function (data) {
				self.SCEDetailList.removeAll();
				for (i = 1; i <= $inputQty; i++) {
					var formattedSCEDate = new Date(data[0].ModifiedDate);
					const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
					let formattedDate = formattedSCEDate.getDate() + "-" + months[formattedSCEDate.getMonth()] + "-" + formattedSCEDate.getFullYear();

					self.SCEDetailList.push(new InspectionSCETable(0, data[0].SCElistId, data[0].PartId, "", 0, data[0].Score, data[0].TotalScore, "", data[0].CreatedDate, data[0].CreatedBy, formattedDate, data[0].ModifiedBy,
						data[0].SCEName, data[0].LocationID, data[0].LocationName, data[0].SubLocation, data[0].TagNumber));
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
			if (self.SCEDetails().length > 0) {
				$.each(self.SCEDetails(), function (index, item) {
					item.isShow(false);
				});
			}
			self.getChild(data);
			data.isShow(true);
		}
	};

	self.getSCEDetail();

}

historySCEViewModel = new HistorySCEViewModel();
ko.applyBindings(historySCEViewModel, document.getElementById('historySCE'));
