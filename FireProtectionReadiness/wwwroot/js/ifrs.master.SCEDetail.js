
var scedetailViewModel;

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


function scedetailViewModel() {
    var self;
    self = this;
    //self.isShow = ko.observable(false);
	var urlPath = window.location.origin;
	self.keyword = ko.observable(null);
	self.rowDetails = ko.observableArray([]);
	self.editedSCEName = ko.observable(null);
	self.editedSCECode = ko.observable(null);
	self.editedWeight = ko.observable(null);
	self.editedCategory = ko.observable(null);
    self.selectedData = ko.observable(null);
    self.deletedData = ko.observable(null);

	function SCEDetail(id, SCEName, SCECode, categoryName ,weight, terminalId, modifiedDate, modifiedBy, edit) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.SCEName = ko.observable(SCEName);
		self.SCECode = ko.observable(SCECode);
		self.categoryName = ko.observable(categoryName);
		self.weight = ko.observable(weight);
		self.modifiedDate = ko.observable(modifiedDate);
		self.modifiedBy = ko.observable(modifiedBy);
		self.newSCEName = ko.observable(null).extend({ required: "" });
		self.newSCECode = ko.observable(null).extend({ required: "" });
		self.newCategoryId = ko.observable(null);
		self.newCategoryName = ko.observable(null);
		self.newTerminalId = ko.observable(null);
		self.newWeight = ko.observable(null).extend({ required: "" });
		self.edit = ko.observable(false);
		self.isShow = ko.observable(false);
	}

	function PartDetail(id,  tagNumber, locationName, subLocation, modifiedDate,modifiedBy) {
		var self;

		self = this;
		self.id = ko.observable(id);
		self.tagNumber = ko.observable(tagNumber);
		self.locationName = ko.observable(locationName);
		self.subLocation = ko.observable(subLocation);
		self.modifiedDate = ko.observable(modifiedDate);
		self.modifiedBy = ko.observable(modifiedBy);
		self.newSCEName = ko.observable(null).extend({ required: "" });
		self.newSCECode = ko.observable(null).extend({ required: "" });
		self.newCategoryId = ko.observable(null);
		self.newWeight = ko.observable(null).extend({ required: "" });
	}



	self.sceDetails = ko.observableArray([]);

	self.getSCEDetail = function () {
		$.ajax({
			url: urlPath + "/api/masterSetting/getSCEDetail/" + self.keyword(),
			type: "GET",
			success: function (data) {
				var sceDetail;
				sceDetail = ko.utils.arrayMap(data, function (ed) {
					return new SCEDetail(
						ed.id,
						ed.sceName,
						ed.sceCode,
						ed.categoryName,
						ed.weight,
						ed.modifiedDate,
						ed.modifiedBy,
						null,
						null,
						null,
						null,
						null,
						false,
						false
					)
				});
				console.log(sceDetail);
				self.sceDetails(sceDetail);
			},
			error: function (xhr) {
				if (self.keyword = "null") {
					location.reload();
				}
				//alert(xhr.responseText);
			}
		});
	};

	self.getChild = function (data) {
		$.ajax({
			type: "GET",
			url: urlPath + "/api/masterSetting/getSCEDetails/" + data.id() ,
			success: function (data) {
				var childData;
				childData = ko.utils.arrayMap(data, function (item) {
					return new PartDetail(
						item.id,
						item.tagNumber,
						item.locationName,
						item.subLocation,
						item.modifiedDate,
						item.modifiedBy
						
					);
				});
				self.rowDetails(childData);
			},
			error: function (xhr) {
				
				alert(xhr.responseText);
			}
		});
	}


	self.saveSCE = function (data) {
		var d = ko.toJSON(data);
  
			$.ajax({
				url: urlPath + "/api/masterSetting/insertSCEDetail/",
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

	self.updateSCE = function (data) {
		var d = ko.toJSON(data);
		$.ajax({
			url: urlPath + "/api/masterSetting/updateSCEDetail/",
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

    self.selectData = function (data) {
        self.selectedData = data.id();
    };


	self.deleteSCE = function () {
        $.ajax({
			url: urlPath + "/api/masterSetting/deleteSCEDetail/" + self.selectedData,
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

	self.editSCE = function (data) {
		ko.utils.arrayForEach(self.sceDetails(), function (item) {
			item.edit(false);
		});

		ko.observable(data);
		data.edit(true);
	};

	self.cancelEquipment = function (data) {
		data.edit(false);
		
	};
	

	self.showDetail = function (data) {
		self.rowDetails.removeAll();
        if (!!data.isShow()) {
            data.isShow(false);
		} else {
			if (self.sceDetails().length > 0) {
				$.each(self.sceDetails(), function (index, item) {
					item.isShow(false);
				});
			}
			self.getChild(data);
			data.isShow(true);
        }
    };


	self.getSCEDetail();
}

scedetailViewModel = new scedetailViewModel();
ko.applyBindings(scedetailViewModel, document.getElementById('masterscedetail'));


$(document).ready(function () {
	$('button[type="submit"]').attr('disabled', true);
	$('input[name="scename"],input[name="scecode"],input[name="eqweight"]').on('keyup', function () {
		var text_name = $('input[name="scename"]').val();
		var text_code = $('input[name="scecode"]').val();
		var text_weight = $('input[name="eqweight"]').val();
		if (text_name == '' || text_code == '' || text_weight == '' ) {
			$('button[type="submit"]').attr('disabled', true);
		} else {
			$('button[type="submit"]').attr('disabled', false);
		}
	});
});

