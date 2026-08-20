<template>
  <div class="container my-4">
    <div class="d-flex flex-column">
      <div
        v-for="(row, rowIndex) in rows"
        :key="rowIndex"
        class="d-flex justify-content-center flex-wrap"
        :style="{
          gridTemplateColumns: `repeat(${stepsPerRow}, 1fr)`,
          direction: rowIndex % 2 === 1 ? 'rtl' : 'ltr',
          position: 'relative',
        }"
      >
        <div
          v-for="(step, stepIndex) in row"
          :id="step.reviewOrder + `_` + step.pathSeqNo"
          :key="stepIndex"
          class="d-flex flex-column position-relative audit-step"
          :class="[rowIndex % 2 === 0 ? 'align-items-start' : 'align-items-end']"
        >
          <!-- 節點圓圈 -->
          <div
            class="rounded-circle d-flex approval-node"
            :class="getStatusClass(step.status)"
            style="z-index: 1"
          />

          <!-- 垂直連線（最後一個節點接下一行） -->
          <div
            v-if="showVerticalLine(rowIndex, stepIndex)"
            class="vertical-connector"
            :class="getStatusClass(step.status)"
          />
          <!-- 水平連線 -->
          <div
            v-if="!isTurnNode(rowIndex, stepIndex) && !showVerticalLine(rowIndex, stepIndex)"
            class="horizontal-line"
            :class="getStatusClass(step.status)"
            style="top: 5px"
          />
          <!-- 節點文字 -->
          <div
            class="step-name-container"
            style="color: black"
          >
            <div style="margin-right: 30px">
              {{ step.reviewOrder }} <br>
              {{ step.reviewOrderName }} <br>
              <template v-if="step.reviewOrder != '0' && step.reviewOrder != 'Z'">
                {{ step.reviewOuName }} / {{ step.reviewerName }}<br>
              </template>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { defineEmits, computed } from 'vue';

const props = defineProps({
  steps: Object
});

const emit = defineEmits(['node-click']);

const stepsPerRow1 = 8; // 每行顯示的節點數量，默認為 8

const stepsPerRow = computed(() => {
  if (!Array.isArray(props.steps)) {return 1;}
  const totalSteps = props.steps.length;

  if (totalSteps <= 4) {return totalSteps;}
  if (totalSteps >= 10) {return Math.ceil(totalSteps / 2);}
  return 8;
});

const rows = computed(() => {
  const result = [];

  if (Array.isArray(props.steps)) {
    for (let i = 0; i < props.steps.length; i += stepsPerRow.value) {
      result.push(props.steps.slice(i, i + stepsPerRow.value));
    }
  }
  return result;
});

const isTurnNode = (rowIndex, stepIndex) => {
  return stepIndex === rows.value[rowIndex].length - 1;
};

const getStatusClass = status => {
  switch (status) {
    case 'default':
      return '';
    case 'pending':
      return 'pending';
    case 'approved':
      return 'approved';
    case 'canceled':
      return 'reject';
    case 'rejected':
      return 'rejected';
  }
};

const onNodeClick = (step, index) => {
  emit('node-click', { step, index });
};

// const isOddRowTurnNode = (rowIndex, stepIndex) => {
//   // 判斷是否為基數行
//   const isOddRow = rowIndex % 2 === 1;
//   if (isOddRow) {
//     const isFirstInRow = stepIndex === 0;
//     return !isFirstInRow;
//   }

//   return true;
// };

const showVerticalLine = (rowIndex, stepIndex) => {
  const isLastInRow = stepIndex === rows.value[rowIndex].length - 1;
  const hasNextRow = rowIndex < rows.value.length - 1;
  return isLastInRow && hasNextRow;
};
</script>

<style scoped>
.audit-step {
  position: relative;
}

.horizontal-line {
  border-top: 2px solid #dfdfdf;
  width: 100%;
  position: absolute;
}

.horizontal-line.approved {
  border-top: 2px solid #9bcfd8;
}

.horizontal-line.rejected {
  border-top: 2px solid red;
}

.horizontal-line.right-to-left {
  right: 50%;
  transform: translateX(0%);
}

.vertical-connector {
  position: absolute;
  width: 90%;
  height: calc(100% + 2px);
  top: 5px;
  border-radius: 0px 50px 50px 0px;
  border: 3px solid #dfdfdf;
  border-left: none;
}

.vertical-connector.approved {
  border: 2px solid #9bcfd8;
}

.vertical-connector.rejected {
  border: 2px solid red;
}

/* .vertical-connector.reject {
  border: 3px solid #9bcfd8;
} */

.step-name-container {
  display: flex;
  justify-content: left;
  margin: 6px 0px 20px 0px;
  text-align: left;
  width: 100%;
}

.step-name {
  position: absolute;
  top: 50%;
  transform: translateY(-50%);
  white-space: nowrap;
  text-align: center;
}

/* 審核狀態  */
.approval-node {
  background: #c5c5c5;
  width: 12px;
  height: 12px;
  z-index: 1;
}

.approval-node.approved {
  background: #9bcfd8;
  border: 3px solid #9bcfd8;
}

.approval-node.rejected {
  background: red;
  border: 3px solid red;
}

.approval-node.pending {
  background: #a6f2ff;
  border: 2px solid #9bcfd8;
}
</style>
