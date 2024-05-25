document.addEventListener("DOMContentLoaded", () => {
    const formElement = document.getElementById("upload-form") as HTMLFormElement;
    const uploadButton = document.getElementById("upload-button") as HTMLButtonElement;
    const imageElement = document.getElementById("uploaded-image") as HTMLImageElement;
    const imagePurposeElement = document.getElementById("imagePurpose") as HTMLInputElement;
    const companyNameElement = document.getElementById("companyName") as HTMLInputElement;
    let fileName: string | null;
    const imagePurpose = imagePurposeElement.value;
    let imageType: string | null;

    uploadButton.addEventListener("click", async function () {
        await updateFileVariables();
        await uploadFile();
    });

    async function updateFileVariables() {
        fileName = getFileName();
        if (!fileName) {
            alert("Please select a file to upload.");
            return;
        }

        if (imagePurpose === "ChangeLogo") {
            if (companyNameElement) {
                imageType = fileName.split(".")[1];
                var companyName = companyNameElement.value
                while (companyName.includes(" ")) companyName = companyName.replace(" ", "_")
                fileName = `new_logo_${companyName}.${imageType}`;
            }
        }
    }

    function getFileName(): string | null {
        const fileInput = document.getElementById("upload-input") as HTMLInputElement;
        if (fileInput) {
            const files = fileInput.files;
            if (files && files.length > 0) {
                return files[0].name;
            }
        }
        return null;
    }

    async function linkImageToQuestion(fileName: string, questionId: string): Promise<boolean> {
        try {
            const response = await fetch(`/api/files/linkQuestion/${questionId}`, {
                method: "POST",
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(fileName)
            });
            return response.ok;
        } catch (error) {
            console.error("Error linking image to question:", error);
            return false;
        }
    }

    async function linkLogoToCompany(fileName: string): Promise<boolean> {
        try {
            const response = await fetch(`/api/files/linkLogo`, {
                method: "POST",
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(fileName)
            });
            return response.ok;
        } catch (error) {
            console.error("Error linking logo to company:", error);
            return false;
        }
    }

    async function linkImageToProject(fileName: string, projectId: string): Promise<boolean> {
        try {
            const response = await fetch(`/api/files/LinkProject/${projectId}`, {
                method: "POST",
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(fileName)
            });
            return response.ok;
        } catch (error) {
            console.error("Error linking image to project:", error);
            return false;
        }
    }

    async function linkImageToFlow(fileName: string, flowId: number): Promise<boolean> {
        try {
            const response = await fetch(`/api/files/LinkFlow/${flowId}`, {
                method: "POST",
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(fileName)
            });
            return response.ok;
        } catch (error) {
            console.error("Error linking image to flow:", error);
            return false;
        }
    }

    async function linkImageToSubTheme(fileName: string, subthemeId: number): Promise<boolean> {
        try {
            const response = await fetch(`/api/files/LinkSubTheme/${subthemeId}`, {
                method: "POST",
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(fileName)
            });
            return response.ok;
        } catch (error) {
            console.error("Error linking image to subtheme:", error);
            return false;
        }
    }

    async function uploadFile(): Promise<void> {
        const linkObjectIdElement = document.getElementById("linkObjectId") as HTMLInputElement;
        const formData = new FormData(formElement);

        try {
            if (imagePurpose && fileName) {
                // Check if the file already exists in the bucket
                const fileExistsResponse = await fetch(`/api/files/${fileName}`);
                if (fileExistsResponse.ok && imagePurpose != "ChangeLogo") {
                    // File already exists, link it to the appropriate object
                    if (linkObjectIdElement && parseInt(linkObjectIdElement.value) > 0) {
                        switch (imagePurpose) {
                            case "LinkToQuestion":
                                const questionSuccess = await linkImageToQuestion(fileName, linkObjectIdElement.value);
                                if (questionSuccess) {
                                    alert("Image linked to question successfully!");
                                    imageElement.src = fileExistsResponse.url;
                                } else {
                                    alert("Failed to link the existing image to the question.");
                                }
                                break;
                            case "LinkToProject":
                                const projectSuccess = await linkImageToProject(fileName, linkObjectIdElement.value);
                                if (projectSuccess) {
                                    alert("Image linked to project successfully!");
                                    imageElement.src = fileExistsResponse.url;
                                } else {
                                    alert("Failed to link the existing image to the project.");
                                }
                                break;
                            case "LinkToFlow":
                                const flowSuccess = await linkImageToFlow(fileName, parseInt(linkObjectIdElement.value));
                                if (flowSuccess) {
                                    alert("Image linked to flow successfully!");
                                    imageElement.src = fileExistsResponse.url;
                                } else {
                                    alert("Failed to link the existing image to the flow.");
                                }
                                break;
                            case "LinkToSubTheme":
                                const subthemeSuccess = await linkImageToSubTheme(fileName, parseInt(linkObjectIdElement.value));
                                if (subthemeSuccess) {
                                    alert("Image linked to subtheme successfully!");
                                    imageElement.src = fileExistsResponse.url;
                                } else {
                                    alert("Failed to link the existing image to the subtheme.");
                                }
                                break;
                        }
                    }
                } else {
                    const uploadResponse = await fetch(`/api/files/upload/${fileName}`, {
                        method: "POST",
                        body: formData
                    });

                    if (uploadResponse.ok) {
                        const responseObject = await uploadResponse.json() as { url: string };
                        imageElement.src = responseObject.url;
                        console.log(`Here is the image in the cloud: ${responseObject.url}`);

                        if (linkObjectIdElement && parseInt(linkObjectIdElement.value) > 0) {
                            switch (imagePurpose) {
                                case "LinkToQuestion":
                                    const questionUploadSuccess = await linkImageToQuestion(fileName, linkObjectIdElement.value);
                                    if (questionUploadSuccess) {
                                        alert("Upload succeeded and image linked to question!");
                                    } else {
                                        alert("Image uploaded, but failed to link to question.");
                                    }
                                    break;
                                case "LinkToProject":
                                    const projectUploadSuccess = await linkImageToProject(fileName, linkObjectIdElement.value);
                                    if (projectUploadSuccess) {
                                        alert("Upload succeeded and image linked to project!");
                                    } else {
                                        alert("Image uploaded, but failed to link to project.");
                                    }
                                    break;
                                case "LinkToFlow":
                                    const flowUploadSuccess = await linkImageToFlow(fileName, parseInt(linkObjectIdElement.value));
                                    if (flowUploadSuccess) {
                                        alert("Upload succeeded and image linked to flow!");
                                    } else {
                                        alert("Image uploaded, but failed to link to flow.");
                                    }
                                    break;
                                case "LinkToSubTheme":
                                    const subthemeUploadSuccess = await linkImageToSubTheme(fileName, parseInt(linkObjectIdElement.value));
                                    if (subthemeUploadSuccess) {
                                        alert("Upload succeeded and image linked to subtheme!");
                                    } else {
                                        alert("Image uploaded, but failed to link to subtheme.");
                                    }
                                    break;
                                default:
                                    alert("Upload succeeded!");
                                    break;
                            }
                        } else if (imagePurpose == "ChangeLogo") {
                            const logoSuccess = await linkLogoToCompany(fileName);
                            if (logoSuccess) {
                                alert("Logo linked to company successfully!");
                            } else {
                                alert("Failed to link the logo to the company.");
                            }
                        }
                    }
                }
            }
        } catch (error) {
            console.error("Error:", error);
        }
    }
});
