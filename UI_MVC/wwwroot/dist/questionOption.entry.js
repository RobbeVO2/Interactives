/******/ (() => { // webpackBootstrap
/******/ 	"use strict";
/******/ 	var __webpack_modules__ = ({

/***/ "./src/js/modules/Question/AddOptionsToQuestionsPage.ts":
/*!**************************************************************!*\
  !*** ./src/js/modules/Question/AddOptionsToQuestionsPage.ts ***!
  \**************************************************************/
/***/ (() => {


document.addEventListener('DOMContentLoaded', function () {
    var dynamicOptions = document.querySelector('#dynamic-options');
    var addButton = document.querySelector('#add-more-option-button');
    var optionIndex = 1; // Start indexing from 1 if you already have one input
    var addOption = function () {
        var newOptionInput = document.createElement('input');
        newOptionInput.type = 'text';
        newOptionInput.name = "Options[".concat(optionIndex, "].Text");
        newOptionInput.placeholder = 'Enter an option';
        newOptionInput.classList.add('form-control', 'mb-2');
        dynamicOptions.appendChild(newOptionInput);
        optionIndex++;
    };
    addButton === null || addButton === void 0 ? void 0 : addButton.addEventListener('click', addOption); // Safeguarding against null elements
});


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
/******/ 		__webpack_modules__[moduleId](module, module.exports, __webpack_require__);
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
// This entry need to be wrapped in an IIFE because it need to be isolated against other modules in the chunk.
(() => {
/*!*******************************************************!*\
  !*** ./src/js/entrypoints/Question/optionquestion.js ***!
  \*******************************************************/
__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _modules_Question_AddOptionsToQuestionsPage_ts__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../../modules/Question/AddOptionsToQuestionsPage.ts */ "./src/js/modules/Question/AddOptionsToQuestionsPage.ts");
/* harmony import */ var _modules_Question_AddOptionsToQuestionsPage_ts__WEBPACK_IMPORTED_MODULE_0___default = /*#__PURE__*/__webpack_require__.n(_modules_Question_AddOptionsToQuestionsPage_ts__WEBPACK_IMPORTED_MODULE_0__);
﻿
})();

/******/ })()
;
//# sourceMappingURL=questionOption.entry.js.map