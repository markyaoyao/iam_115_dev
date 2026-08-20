<template>
  <div
    :id="sendSelectId"
    class="dropdown select_dropdown"
  >
    <input
      :id="inputId"
      class="btn btn_input_select_dropdown dropdown-toggle"
      :class="{ error: error }"
      :value="sendSelectItem"
      type="button"
      data-bs-toggle="dropdown"
      aria-expanded="false"
      @blur="validateDropdown(sendSelectItem)"
    >
    <div class="color-red">
      {{ errorMessage }}
    </div>
    <ul
      v-show="showDropdownMenu"
      class="dropdown-menu"
    >
      <li
        v-for="(item, index, id) in sendGroup"
        :key="id"
        :value="item.id"
        @click.prevent="sendSelectGroup(item)"
      >
        <span v-show="sendHasIndex"> {{ index }} -</span> {{ item.subject }}
      </li>
    </ul>
  </div>
</template>

<script setup>
const props = defineProps({
  sendSelectId: { type: String },
  inputId: { type: String },
  sendSelectItem: { type: String },
  sendGroup: { type: Array },
  error: { type: Boolean },
  sendHasIndex: { type: Boolean },
  errorMessage: { type: String },
  showDropdownMenu: { type: Boolean }
});
const emits = defineEmits(['sendSelectGroup', 'validateDropdown']);
const sendSelectGroup = item => {
  emits('sendSelectGroup', item);
};
const validateDropdown = item => {
  console.log(item);
  emits('validateDropdown', item);
};
</script>
