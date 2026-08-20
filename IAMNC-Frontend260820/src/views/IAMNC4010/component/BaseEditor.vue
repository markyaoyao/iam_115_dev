<template>
  <div>
    <ckeditor v-model="editorConten" :editor="ClassicEditor" :config="config" />
  </div>
</template>
<script setup>
import { computed, defineProps, defineEmits } from 'vue';
import {
  ClassicEditor,
  Essentials,
  Paragraph,
  Bold,
  Italic,
  Font,
  Heading,
  Underline,
  Strikethrough,
  Indent,
  Subscript,
  Superscript,
  RemoveFormat,
  Alignment,
  List,
  Link,
  HorizontalLine
} from 'ckeditor5';
// import { FormatPainter } from 'ckeditor5-premium-features'
import { Ckeditor } from '@ckeditor/ckeditor5-vue';
import 'ckeditor5/ckeditor5.css';
// import 'ckeditor5-premium-features/ckeditor5-premium-features.css'

const props = defineProps({
  modelValue: {
    type: String,
    required: true
  }
});

/* ---------- 雙向綁定代理 computed ---------- */
const emit = defineEmits(['update:modelValue']);

const editorConten = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
});

const config = computed(() => {
  return {
    licenseKey: import.meta.env.VITE_CKEDITOR, // Or 'GPL'.
    plugins: [
      Essentials,
      Paragraph,
      Bold,
      Italic,
      Font,
      Heading,
      Underline,
      Strikethrough,
      Indent,
      Subscript,
      Superscript,
      RemoveFormat,
      Alignment,
      List,
      Link,
      HorizontalLine
    ],
    toolbar: {
      items: [
        'heading',
        'fontfamily',
        'fontsize',
        'fontColor',
        '|',
        'bold',
        'italic',
        'Underline',
        'strikethrough',
        '|',
        'subscript',
        'superscript',
        'removeFormat',
        '|',
        'alignment',
        '|',
        'bulletedList',
        'numberedList',
        'indent',
        'outdent',
        '|',
        'link',
        'horizontalLine',
        '|',
        'undo',
        'redo',
        '|'
      ],
      shouldNotGroupWhenFull: true
    }
  };
});
</script>

<style lang="scss" scoped>
:deep(.ck.ck-content) {
  min-height: 300px;
}
</style>
