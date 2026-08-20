<template>
  <div
    :id="sendId"
    class="select_multiple_dropdown"
  >
    <label
      class="col-sm-special col-form-label"
      :for="sendFor"
    >{{ sendLabel }}</label>
    <div class="dropdown select_dropdown">
      <button
        class="btn btn_input_select_dropdown dropdown-toggle"
        type="button"
        data-bs-toggle="dropdown"
        aria-expanded="false"
      >
        {{ sendButtonSubject }}
      </button>

      <ul class="dropdown-menu">
        <li
          v-for="(item, id) in sendSelectDropDownLists"
          :key="id"
        >
          <div class="form-check">
            <input
              :id="item.id"
              class="form-check-input"
              type="checkbox"
              :value="item.title"
              :checked="item.checked"
              @click="sendSelect(item)"
            >
            <label
              class="form-check-label"
              for="checkDefault"
            >
              {{ item.subject }}
            </label>
          </div>
        </li>
        <li class="type_child_dropdown_result">
          <span
            v-for="item in sendResultLists"
            :key="item.id"
          > {{ item.subject }},</span>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
// multipleButtonSubject
const props = defineProps({
  sendId: { type: String },
  sendFor: { type: String },
  sendLabel: { type: String },
  sendButtonSubject: { type: String },
  sendSelectDropDownLists: { type: Object },
  sendResultLists: { type: Object }
});

const emits = defineEmits(['sendSelect']);
const sendSelect = item => {
  emits('sendSelect', item);
};
</script>
