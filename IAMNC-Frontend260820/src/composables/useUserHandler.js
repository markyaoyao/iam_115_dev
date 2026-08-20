import { ref } from 'vue';
import { iamCommon } from '../../../api/modules/request.js';
import { useRouter } from 'vue-router';

export function useUserHandler(formData, queryUserStore) {
  const router = useRouter();
  const userListOfSameUnit = ref([]);
  const selectedUsersList = ref([]);
  const getUsersOfSameUnitByUnit = async () => {
    try {
      const { data } = await iamCommon.getUsersOfSameUnitByUnit({
        OrgBranchCode: formData.submitBranchCode,
        OrgOuID: formData.applyerOuId,
        BranchCode: formData.branchCode
      });

      const result = data;
      if (result.success == true) {
        if (result.data != null) {
          const options = result.data
            .filter(item => item.userId !== formData.applyerId)
            .map(item => ({
              value: item.userId,
              label: `${item.userId}-${item.userName}`
            }));

          userListOfSameUnit.value = options;

          selectedUsersList.value = [
            {
              value: formData.applyerId,
              label: `${formData.applyerId}-${formData.applyerName}`
            }
          ];

          return result;
        } else {
          console.error(` getUsersOfSameUnitByUnit : ${result.message}`);
        }
      }
    } catch (error) {
      console.error('getUsersOfSameUnitByUnit failed', error);
    }
  };

  const queryUserInfo = async () => {
    const result = await getUsersOfSameUnitByUnit();
    console.log('queryUserInfo result:', result);
    if (result != null) {
      const users = (result.data = result.data.map((item, idx) => ({
        item: idx + 1, // 項次
        ...item,
        ouId: formData.applyerOuId // 預設使用填表人原隸屬單位
      })));

      queryUserStore.setSearchParams({
        branchCode: formData.branchCode,
        ouId: formData.applyerOuId,
        data: users
      });
    }
    router.push({ name: 'IAMNC2020S04' });
  };

  return {
    userListOfSameUnit,
    selectedUsersList,
    getUsersOfSameUnitByUnit,
    queryUserInfo
  };
}
