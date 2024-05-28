var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) {
        return value instanceof P ? value : new P(function (resolve) {
            resolve(value);
        });
    }

    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) {
            try {
                step(generator.next(value));
            } catch (e) {
                reject(e);
            }
        }

        function rejected(value) {
            try {
                step(generator["throw"](value));
            } catch (e) {
                reject(e);
            }
        }

        function step(result) {
            result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected);
        }

        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __generator = (this && this.__generator) || function (thisArg, body) {
    var _ = {
        label: 0, sent: function () {
            if (t[0] & 1) throw t[1];
            return t[1];
        }, trys: [], ops: []
    }, f, y, t, g;
    return g = {
        next: verb(0),
        "throw": verb(1),
        "return": verb(2)
    }, typeof Symbol === "function" && (g[Symbol.iterator] = function () {
        return this;
    }), g;

    function verb(n) {
        return function (v) {
            return step([n, v]);
        };
    }

    function step(op) {
        if (f) throw new TypeError("Generator is already executing.");
        while (g && (g = 0, op[0] && (_ = 0)), _) try {
            if (f = 1, y && (t = op[0] & 2 ? y["return"] : op[0] ? y["throw"] || ((t = y["return"]) && t.call(y), 0) : y.next) && !(t = t.call(y, op[1])).done) return t;
            if (y = 0, t) op = [op[0] & 2, t.value];
            switch (op[0]) {
                case 0:
                case 1:
                    t = op;
                    break;
                case 4:
                    _.label++;
                    return {value: op[1], done: false};
                case 5:
                    _.label++;
                    y = op[1];
                    op = [0];
                    continue;
                case 7:
                    op = _.ops.pop();
                    _.trys.pop();
                    continue;
                default:
                    if (!(t = _.trys, t = t.length > 0 && t[t.length - 1]) && (op[0] === 6 || op[0] === 2)) {
                        _ = 0;
                        continue;
                    }
                    if (op[0] === 3 && (!t || (op[1] > t[0] && op[1] < t[3]))) {
                        _.label = op[1];
                        break;
                    }
                    if (op[0] === 6 && _.label < t[1]) {
                        _.label = t[1];
                        t = op;
                        break;
                    }
                    if (t && _.label < t[2]) {
                        _.label = t[2];
                        _.ops.push(op);
                        break;
                    }
                    if (t[2]) _.ops.pop();
                    _.trys.pop();
                    continue;
            }
            op = body.call(thisArg, _);
        } catch (e) {
            op = [6, e];
            y = 0;
        } finally {
            f = t = 0;
        }
        if (op[0] & 5) throw op[1];
        return {value: op[0] ? op[1] : void 0, done: true};
    }
};
var _this = this;
document.addEventListener('DOMContentLoaded', function () {
    var updateButton = document.querySelector('.btn-outline-warning');
    if (updateButton) {
        updateButton.addEventListener('click', function () {
            return __awaiter(_this, void 0, void 0, function () {
                var projectIdElement, nameInput, endDateInput, descriptionInput, projectId, endDate, updateProjectDto;
                return __generator(this, function (_a) {
                    switch (_a.label) {
                        case 0:
                            projectIdElement = document.querySelector('#projectId');
                            nameInput = document.querySelector('#nameInput');
                            endDateInput = document.querySelector('#endDateInput');
                            descriptionInput = document.querySelector('#descriptionInput');
                            if (!projectIdElement) {
                                console.error("Project ID element not found");
                                return [2 /*return*/];
                            }
                            projectId = parseInt(projectIdElement.innerText.trim());
                            endDate = parseDate(endDateInput.value);
                            updateProjectDto = {
                                Name: nameInput.value,
                                EndDate: endDate,
                                Description: descriptionInput.value
                            };
                            return [4 /*yield*/, updateProject(projectId, updateProjectDto)];
                        case 1:
                            _a.sent();
                            return [2 /*return*/];
                    }
                });
            });
        });
    }
});

function updateProject(projectId, updateProjectDto) {
    return __awaiter(this, void 0, void 0, function () {
        var response, error_1;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    _a.trys.push([0, 2, , 3]);
                    return [4 /*yield*/, fetch("/api/Projects/".concat(projectId), {
                        method: "PUT",
                        headers: {
                            "Accept": "application/json",
                            "Content-Type": "application/json"
                        },
                        body: JSON.stringify(updateProjectDto)
                    })];
                case 1:
                    response = _a.sent();
                    if (response.ok) {
                        alert("Project updated successfully");
                        window.location.reload();
                    } else {
                        console.error("Failed to update project");
                    }
                    return [3 /*break*/, 3];
                case 2:
                    error_1 = _a.sent();
                    console.error("Error updating project:", error_1);
                    return [3 /*break*/, 3];
                case 3:
                    return [2 /*return*/];
            }
        });
    });
}

function parseDate(dateString) {
    // Split the input date string by '-', '/', or '.' to handle different formats
    var parts = dateString.split(/[-\/.]/);
    // Extract the year, month, and day
    var year = parts[2];
    var month = parts[1];
    var day = parts[0];
    // Format the date as 'yyyy-mm-dd' to ensure consistency
    return "".concat(year, "-").concat(month.padStart(2, '0'), "-").concat(day.padStart(2, '0'));
}
