<script setup lang="ts">
// PrimeVue components are declared EXPLICITLY: this extension relies on no global
// registrations from the host. Its frontend knows only window.AT.
import Button from "primevue/button";
import Dialog from "primevue/dialog";
import InputText from "primevue/inputtext";
import { ref, watch } from "vue";

// Shared Rename dialog for families and family types: the current name for reference, the new one to type.
const visible = defineModel<boolean>("visible", { required: true });
const props = withDefaults(
  defineProps<{
    title?: string;
    label?: string;
    currentName: string;
    note?: string | null; // e.g. "renames N merged types"
  }>(),
  { title: "Rename", label: "New name", note: null },
);
const emit = defineEmits<{ submit: [name: string] }>();

const value = ref(props.currentName);

watch(visible, (open) => {
  if (open) value.value = props.currentName;
});

function submit() {
  const v = value.value.trim();
  if (!v) return;
  emit("submit", v);
}
</script>

<template>
  <Dialog
    v-model:visible="visible"
    modal
    dismissableMask
    :header="title"
    :style="{ width: '30rem', maxWidth: '95vw' }"
  >
    <div class="flex flex-col gap-3">
      <p v-if="note" class="text-xs text-amber-600">{{ note }}</p>

      <!-- Current name (stays visible while editing) -->
      <div class="flex flex-col gap-1">
        <span class="text-xs text-surface-500">Current name</span>
        <span class="text-sm font-medium break-all">{{ currentName || "—" }}</span>
      </div>

      <div class="flex flex-col gap-1">
        <label class="text-xs text-surface-500">{{ label }}</label>
        <InputText v-model="value" class="w-full" @keyup.enter="submit" />
      </div>
    </div>

    <template #footer>
      <Button label="Cancel" text severity="secondary" @click="visible = false" />
      <Button
        label="Rename"
        icon="pi pi-check"
        :disabled="!value.trim() || value === currentName"
        @click="submit"
      />
    </template>
  </Dialog>
</template>
