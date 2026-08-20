<template>
  <div v-if="sendOpenAlert" class="alert_default" @click.self="sendCloseAlert">
    <div class="alert_default_main" :style="{ width: sendAlertSize }">
      <div class="alert_default_header">
        <a @click="sendCloseAlert">
          <i class="bi bi-x-lg" />
        </a>
      </div>
      <div class="alert_default_body">
        <div class="date">
          {{ sendDate }}
        </div>
        <!-- <div
          v-show="sendImportant"
          class="important color-red"
        >
          <b>「重要通知」</b>
        </div> -->
        <!-- <p class="content"> -->
        <!-- {{ sendContent }} -->
        <div class="ck-content" v-html="sendContent"></div>
        <!-- </p> -->
        <hr v-if="sendFiles.length" />
        <!-- <h10>檔案下載</h10> -->
        <div v-if="sendFiles.length" class="date text-start">檔案下載</div>
        <ul v-if="sendFiles.length">
          <li v-for="file in sendFiles" :key="file.attSeq">
            <!-- 用名字當文字，用編號去下載 -->
            <a href="javascript:void(0)" @click.stop="downloadFile(file.attSeq, file.fileName)">
              {{ file.fileName }}
            </a>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup>
import { iamnc0003 } from '../../../api/modules/request';
import 'ckeditor5/ckeditor5.css';
const props = defineProps({
  sendOpenAlert: { type: Boolean },
  sendAlertSize: { type: String },
  sendDate: { type: String },
  sendImportant: { type: String },
  sendContent: { type: String },
  sendFiles: { type: Array, default: () => [] }
});

const mimeTypes = {
  txt: 'text/plain',
  pdf: 'application/pdf',
  doc: 'application/msword',
  docx: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
  xls: 'application/vnd.ms-excel',
  xlsx: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
};

const base64ToArrayBuffer = (base64) => {
  const binaryString = window.atob(base64);
  const len = binaryString.length;
  const bytes = new Uint8Array(len);
  for (let i = 0; i < len; i++) {
    bytes[i] = binaryString.charCodeAt(i);
  }
  return bytes.buffer;
};

const getMimeType = (fileName) => {
  const ext = fileName.split('.').pop().toLowerCase();
  return mimeTypes[ext] || 'application/octet-stream';
};

const downloadFile = async (attSeq, fileName) => {
  try {
    const payload = {
      attSeq,
      fileName
    };

    const res = await iamnc0003.getAttFileData(payload);

    // let filename = fileName || 'download.file';
    // const disposition = res.headers['content-disposition'];

    // if (disposition) {
    //   const match = disposition.match(/filename\*?=(?:UTF-8'')?"?([^"]+)"?/i);
    //   if (match && match[1]) {
    //     try {
    //       fileName = decodeURIComponent(match[1]);
    //     } catch {
    //       fileName = match[1];
    //     }
    //   }
    // }
    // console.log('res', res);
    // 建立 Blob

    const base64 = res.data.file;
    // const fileName = res.data.fileName || fileName || 'download';

    const mimeType = getMimeType(fileName);
    const arrayBuffer = base64ToArrayBuffer(base64);
    const blob = new Blob([arrayBuffer], { type: mimeType });

    // 建立暫時 URL 並觸發下載
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    window.URL.revokeObjectURL(url);
  } catch (error) {
    console.log('下載失敗', error);
  }
};

const emits = defineEmits(['sendCloseAlert']);
const sendCloseAlert = () => {
  emits('sendCloseAlert');
};
</script>
