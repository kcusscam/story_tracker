import { ApiError, getJson } from "./api.js";
import type { ReporterDto } from "./types.js";

// ---------------------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------------------

/** document.getElementById with a null check and a typed result. */
function el<T extends HTMLElement = HTMLElement>(id: string): T {
  const found = document.getElementById(id);
  if (!found) throw new Error(`Missing element #${id}`);
  return found as T;
}

function showMessage(text: string, kind: "info" | "error" = "info"): void {
  const box = el("message");
  box.textContent = text;
  box.className = `message ${kind}`;
  box.hidden = false;
}

function errorText(error: unknown): string {
  if (error instanceof ApiError) return `${error.status}: ${error.message}`;
  return error instanceof Error ? error.message : String(error);
}

// ---------------------------------------------------------------------------
// Reporters (worked example: load typed data from the API and render it)
// ---------------------------------------------------------------------------

let reporters: ReporterDto[] = [];

async function loadReporters(): Promise<void> {
  reporters = await getJson<ReporterDto[]>("/api/reporters");
  el<HTMLUListElement>("reporter-list").replaceChildren(...reporters.map(renderReporter));
}

function renderReporter(reporter: ReporterDto): HTMLLIElement {
  const item = document.createElement("li");
  item.className = "reporter";

  const name = document.createElement("strong");
  name.textContent = reporter.name;

  const meta = document.createElement("span");
  meta.className = "muted";
  meta.textContent = `${reporter.beat} · ${reporter.wordsPerDay.toLocaleString()} words/day`;

  const exportButton = document.createElement("button");
  exportButton.type = "button";
  exportButton.className = "secondary";
  exportButton.textContent = "Export";
  exportButton.addEventListener("click", () => exportReporter(reporter));

  item.append(name, meta, exportButton);
  return item;
}

// ---------------------------------------------------------------------------
// TODO (candidate): everything below is yours to implement.
// The HTML for all of it already exists in index.html.
// ---------------------------------------------------------------------------

async function importFeed(): Promise<void> {
  // TODO: call your import endpoint, show the result summary, then reload the stories.
  showMessage("Import is not implemented yet.", "error");
}

async function loadStories(): Promise<void> {
  // TODO: fetch the story list (respecting the filters) and render rows into #story-rows.
  // Clicking a row should call openStory(id).
}

async function openStory(id: number): Promise<void> {
  // TODO: fetch one story, fill in #story-form, show the deadline info, and un-hide #editor.
}

async function saveStory(event: SubmitEvent): Promise<void> {
  event.preventDefault();
  // TODO: build a typed update object from the form, send it to the API,
  // show validation errors in #form-errors, and refresh the list when it succeeds.
}

async function exportReporter(reporter: ReporterDto): Promise<void> {
  // TODO: call your export endpoint and show where the file was written.
  showMessage(`Export for ${reporter.name} is not implemented yet.`, "error");
}

// ---------------------------------------------------------------------------
// Startup
// ---------------------------------------------------------------------------

async function init(): Promise<void> {
  el("import-button").addEventListener("click", importFeed);
  el<HTMLFormElement>("story-form").addEventListener("submit", saveStory);
  el("filter-status").addEventListener("change", loadStories);
  el("filter-section").addEventListener("change", loadStories);
  el("cancel-button").addEventListener("click", () => (el("editor").hidden = true));

  try {
    await loadReporters();
    await loadStories();
  } catch (error) {
    showMessage(errorText(error), "error");
  }
}

void init();
