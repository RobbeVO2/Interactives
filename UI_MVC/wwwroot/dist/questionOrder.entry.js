/******/ (() => { // webpackBootstrap
/******/ 	var __webpack_modules__ = ({

/***/ "./src/js/modules/Subtheme/QuestionsOrder.ts":
/*!***************************************************!*\
  !*** ./src/js/modules/Subtheme/QuestionsOrder.ts ***!
  \***************************************************/
/***/ (() => {

"use strict";

document.addEventListener('DOMContentLoaded', function () {
    var table = document.querySelector('.table'); // Ensure your selector targets the specific table you want.
    if (table) {
        table.addEventListener('click', function (event) {
            var target = event.target;
            if (target.classList.contains('deleteQuestionButton') && target.tagName === 'BUTTON') {
                var questionId = target.getAttribute('data-question-id');
                if (questionId) {
                    removeQuestionFromProject(parseInt(questionId), target);
                }
            }
        });
    }
});
// Allow drop by preventing the default handling of the event
function allowDrop(ev) {
    ev.preventDefault();
}
// Initiate drag by setting the data type and the id of the dragged element
function drag(ev) {
    if (ev.dataTransfer && ev.target) {
        var target = ev.target; // Cast the target to the specific type
        ev.dataTransfer.setData("text/plain", target.id);
    }
}
// Handle the drop of the dragged element
function drop(ev) {
    var _a, _b;
    ev.preventDefault();
    var data = (_a = ev.dataTransfer) === null || _a === void 0 ? void 0 : _a.getData("text/plain");
    if (!data)
        return;
    var draggedElement = document.getElementById(data);
    var dropTarget = ev.target ? ev.target.closest("tr") : null;
    var tableBody = (_b = document.getElementById("questionsTable")) === null || _b === void 0 ? void 0 : _b.querySelector("tbody");
    if (dropTarget && draggedElement && dropTarget !== draggedElement && tableBody) {
        // Insert the dragged element before the drop target
        tableBody.insertBefore(draggedElement, dropTarget);
        // Optionally, you can handle reordering in the backend here
        updateQuestionOrderOnServer();
    }
}
console.log('QuestionsOrder.ts loaded');
// Update the server with the new order of questions
function updateQuestionOrderOnServer() {
    var rows = Array.from(document.querySelectorAll("#questionsTable tr"));
    var ids = rows.map(function (row) { return row.id.replace("question-", ""); }).filter(function (id) { return id.trim() !== ""; });
    console.log("Filtered IDs before sending:", ids);
    if (ids.length === 0) {
        console.error("No valid IDs found, not updating the order.");
        return;
    }
    // Send the new order to the server
    fetch("/api/Subthemes/UpdateQuestionOrder", {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(ids)
    }).then(function (response) {
        // Handle response here
        console.log('Order updated', response);
    }).catch(function (error) {
        console.error('Error updating order', error);
    });
}
function removeQuestionFromProject(questionId, button) {
    fetch("/api/Questions/".concat(questionId), {
        method: "DELETE",
        headers: {
            "Accept": "application/json",
            "Content-Type": "application/json"
        }
    })
        .then(function (response) {
        if (response.ok) {
            var row = button.closest('tr');
            if (row) {
                row.remove(); // Removes the row from the table on successful deletion
            }
        }
        else {
            console.error("Failed to delete the question from the project");
        }
    })
        .catch(function (error) {
        console.error("Error deleting the question:", error);
    });
}


/***/ }),

/***/ "./src/js/modules/Subtheme/UpdateSubtheme.ts":
/*!***************************************************!*\
  !*** ./src/js/modules/Subtheme/UpdateSubtheme.ts ***!
  \***************************************************/
/***/ (function() {

"use strict";

var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __generator = (this && this.__generator) || function (thisArg, body) {
    var _ = { label: 0, sent: function() { if (t[0] & 1) throw t[1]; return t[1]; }, trys: [], ops: [] }, f, y, t, g;
    return g = { next: verb(0), "throw": verb(1), "return": verb(2) }, typeof Symbol === "function" && (g[Symbol.iterator] = function() { return this; }), g;
    function verb(n) { return function (v) { return step([n, v]); }; }
    function step(op) {
        if (f) throw new TypeError("Generator is already executing.");
        while (g && (g = 0, op[0] && (_ = 0)), _) try {
            if (f = 1, y && (t = op[0] & 2 ? y["return"] : op[0] ? y["throw"] || ((t = y["return"]) && t.call(y), 0) : y.next) && !(t = t.call(y, op[1])).done) return t;
            if (y = 0, t) op = [op[0] & 2, t.value];
            switch (op[0]) {
                case 0: case 1: t = op; break;
                case 4: _.label++; return { value: op[1], done: false };
                case 5: _.label++; y = op[1]; op = [0]; continue;
                case 7: op = _.ops.pop(); _.trys.pop(); continue;
                default:
                    if (!(t = _.trys, t = t.length > 0 && t[t.length - 1]) && (op[0] === 6 || op[0] === 2)) { _ = 0; continue; }
                    if (op[0] === 3 && (!t || (op[1] > t[0] && op[1] < t[3]))) { _.label = op[1]; break; }
                    if (op[0] === 6 && _.label < t[1]) { _.label = t[1]; t = op; break; }
                    if (t && _.label < t[2]) { _.label = t[2]; _.ops.push(op); break; }
                    if (t[2]) _.ops.pop();
                    _.trys.pop(); continue;
            }
            op = body.call(thisArg, _);
        } catch (e) { op = [6, e]; y = 0; } finally { f = t = 0; }
        if (op[0] & 5) throw op[1]; return { value: op[0] ? op[1] : void 0, done: true };
    }
};
document.addEventListener('DOMContentLoaded', function () {
    var updateButton = document.querySelector('.btn-outline-warning');
    if (updateButton) {
        updateButton.addEventListener('click', function () {
            var titleInput = document.querySelector('#titleInput');
            var descriptionInput = document.querySelector('#descriptionInput');
            var subThemeIdElement = document.querySelector('#subThemeId');
            if (!subThemeIdElement) {
                console.error("Subtheme ID element not found");
                return;
            }
            var subThemeId = parseInt(subThemeIdElement.innerText.trim());
            var updateSubThemeDto = {
                title: titleInput.value,
                description: descriptionInput.value
            };
            updateSubTheme(subThemeId, updateSubThemeDto);
        });
    }
});
function updateSubTheme(subThemeId, updateSubThemeDto) {
    return __awaiter(this, void 0, void 0, function () {
        var response, error_1;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    _a.trys.push([0, 2, , 3]);
                    return [4 /*yield*/, fetch("/api/Subthemes/".concat(subThemeId), {
                            method: "PUT",
                            headers: {
                                "Accept": "application/json",
                                "Content-Type": "application/json"
                            },
                            body: JSON.stringify(updateSubThemeDto)
                        })];
                case 1:
                    response = _a.sent();
                    if (response.ok) {
                        console.log("Subtheme updated successfully");
                        // Optionally, you can perform any UI updates here if needed
                    }
                    else {
                        console.error("Failed to update Subtheme");
                        // Optionally, you can handle error responses here
                    }
                    return [3 /*break*/, 3];
                case 2:
                    error_1 = _a.sent();
                    console.error("Error updating Subtheme:", error_1);
                    return [3 /*break*/, 3];
                case 3: return [2 /*return*/];
            }
        });
    });
}


/***/ }),

/***/ "./src/js/modules/Subtheme/Subthemes.js":
/*!**********************************************!*\
  !*** ./src/js/modules/Subtheme/Subthemes.js ***!
  \**********************************************/
/***/ (() => {

﻿document.addEventListener("DOMContentLoaded", function() {
    const table = document.querySelector(".table");

    table.addEventListener("click", function(event) {
        if (event.target.classList.contains("deleteSubthemeButton")) {
            const subthemeId = event.target.getAttribute('data-subtheme-id');
            removeSubthemeFromFlow(subthemeId, event.target);
        }
    });
});

async function removeSubthemeFromFlow(subthemeId, button) {
    try {
        const response = await fetch(`/api/Subthemes/${subthemeId}`, {
            method: "DELETE",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            }
        });

        if (response.ok) {
            const row = button.closest("tr");
            row.remove();
        } else {
            console.error("Failed to delete the subtheme");
        }
    } catch (error) {
        console.error("Error deleting the subtheme:", error);
    }
}

/***/ })

/******/ 	});
/************************************************************************/
/******/ 	// The module cache
/******/ 	var __webpack_module_cache__ = {};
/******/ 	
/******/ 	// The require function
/******/ 	function __webpack_require__(moduleId) {
/******/ 		// Check if module is in cache
/******/ 		var cachedModule = __webpack_module_cache__[moduleId];
/******/ 		if (cachedModule !== undefined) {
/******/ 			return cachedModule.exports;
/******/ 		}
/******/ 		// Create a new module (and put it into the cache)
/******/ 		var module = __webpack_module_cache__[moduleId] = {
/******/ 			// no module.id needed
/******/ 			// no module.loaded needed
/******/ 			exports: {}
/******/ 		};
/******/ 	
/******/ 		// Execute the module function
/******/ 		__webpack_modules__[moduleId].call(module.exports, module, module.exports, __webpack_require__);
/******/ 	
/******/ 		// Return the exports of the module
/******/ 		return module.exports;
/******/ 	}
/******/ 	
/************************************************************************/
/******/ 	/* webpack/runtime/compat get default export */
/******/ 	(() => {
/******/ 		// getDefaultExport function for compatibility with non-harmony modules
/******/ 		__webpack_require__.n = (module) => {
/******/ 			var getter = module && module.__esModule ?
/******/ 				() => (module['default']) :
/******/ 				() => (module);
/******/ 			__webpack_require__.d(getter, { a: getter });
/******/ 			return getter;
/******/ 		};
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/define property getters */
/******/ 	(() => {
/******/ 		// define getter functions for harmony exports
/******/ 		__webpack_require__.d = (exports, definition) => {
/******/ 			for(var key in definition) {
/******/ 				if(__webpack_require__.o(definition, key) && !__webpack_require__.o(exports, key)) {
/******/ 					Object.defineProperty(exports, key, { enumerable: true, get: definition[key] });
/******/ 				}
/******/ 			}
/******/ 		};
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/hasOwnProperty shorthand */
/******/ 	(() => {
/******/ 		__webpack_require__.o = (obj, prop) => (Object.prototype.hasOwnProperty.call(obj, prop))
/******/ 	})();
/******/ 	
/******/ 	/* webpack/runtime/make namespace object */
/******/ 	(() => {
/******/ 		// define __esModule on exports
/******/ 		__webpack_require__.r = (exports) => {
/******/ 			if(typeof Symbol !== 'undefined' && Symbol.toStringTag) {
/******/ 				Object.defineProperty(exports, Symbol.toStringTag, { value: 'Module' });
/******/ 			}
/******/ 			Object.defineProperty(exports, '__esModule', { value: true });
/******/ 		};
/******/ 	})();
/******/ 	
/************************************************************************/
var __webpack_exports__ = {};
// This entry need to be wrapped in an IIFE because it need to be in strict mode.
(() => {
"use strict";
/*!******************************************************!*\
  !*** ./src/js/entrypoints/Subtheme/questionOrder.js ***!
  \******************************************************/
__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _modules_Subtheme_QuestionsOrder_ts__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../../modules/Subtheme/QuestionsOrder.ts */ "./src/js/modules/Subtheme/QuestionsOrder.ts");
/* harmony import */ var _modules_Subtheme_QuestionsOrder_ts__WEBPACK_IMPORTED_MODULE_0___default = /*#__PURE__*/__webpack_require__.n(_modules_Subtheme_QuestionsOrder_ts__WEBPACK_IMPORTED_MODULE_0__);
/* harmony import */ var _modules_Subtheme_Subthemes_js__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../modules/Subtheme/Subthemes.js */ "./src/js/modules/Subtheme/Subthemes.js");
/* harmony import */ var _modules_Subtheme_Subthemes_js__WEBPACK_IMPORTED_MODULE_1___default = /*#__PURE__*/__webpack_require__.n(_modules_Subtheme_Subthemes_js__WEBPACK_IMPORTED_MODULE_1__);
/* harmony import */ var _modules_Subtheme_UpdateSubtheme__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../../modules/Subtheme/UpdateSubtheme */ "./src/js/modules/Subtheme/UpdateSubtheme.ts");
/* harmony import */ var _modules_Subtheme_UpdateSubtheme__WEBPACK_IMPORTED_MODULE_2___default = /*#__PURE__*/__webpack_require__.n(_modules_Subtheme_UpdateSubtheme__WEBPACK_IMPORTED_MODULE_2__);
﻿


})();

/******/ })()
;
//# sourceMappingURL=questionOrder.entry.js.map