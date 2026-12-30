const form = document.querySelector("form");
const image = document.querySelector("img");
const save = document.querySelector("#save");
const status = document.querySelector("#status");

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  status.textContent = "";
  try {
    const { DataUri } = await window.AT.invoke("examples.qr.MakeQrCode", { text: form.elements.text.value });
    image.src = save.href = DataUri;
    image.alt = `QR code: ${form.elements.text.value}`;
    image.hidden = save.hidden = false;
  } catch (error) {
    status.textContent = error.message;
  }
});
