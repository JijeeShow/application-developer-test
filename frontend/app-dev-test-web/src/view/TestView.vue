<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import type { FormInstance, FormRules, UploadFile } from 'element-plus'
import { ElMessage, ElNotification } from 'element-plus'
import { getOccupations, type Occupation } from '@/api/occupation'
import { saveUser } from '@/api/user'
import { SEX_OPTIONS } from '@/constants/sex'
import { getStatus } from '@/api/http'
import { User } from '@lucide/vue'
import { useBase64 } from '@vueuse/core'

// occupation dropdown, loaded from the API when the page opens
const occupations = ref<Occupation[]>([])
const occupationsLoading = ref(false)

async function loadOccupations() {
  occupationsLoading.value = true
  try {
    occupations.value = await getOccupations()
  } catch {
  } finally {
    occupationsLoading.value = false
  }
}

onMounted(loadOccupations)

const formRef = ref<FormInstance>()
const form = reactive({
  firstName: '',
  lastName: '',
  email: '',
  phone: '',
  profile: '',
  birthday: '',
  occupationId: undefined as number | undefined,
  sex: '' as string | '',
})

const trigger = ['blur', 'change']
const fileSizeLimit = 5

const takenEmail = ref('')

const rules: FormRules = {
  firstName: [
    { required: true, message: 'please provide your first name', trigger },
    { pattern: /^[a-zA-Z]+$/, message: 'first name must contain only English letters', trigger },
  ],
  lastName: [
    { required: true, message: 'please provide your last name', trigger },
    { pattern: /^[a-zA-Z]+$/, message: 'last name must contain only English letters', trigger },
  ],
  email: [
    { required: true, message: 'please provide your email', trigger },
    { type: 'email', message: 'please provide a valid email', trigger },
    {
      pattern: /^[a-zA-Z0-9._+@-]+$/,
      message: 'email must contain only English letters and special characters',
      trigger,
    },
    {
      validator: (_rule, value, callback) =>
        value && value === takenEmail.value
          ? callback(new Error('this email is already registered'))
          : callback(),
      trigger,
    },
  ],
  phone: [
    { required: true, message: 'please provide your phone number', trigger },
    { pattern: /^0\d{8,9}$/, message: 'please provide a valid phone number', trigger },
  ],
  profile: [{ required: true, message: 'please select any profile image', trigger }],
  birthday: [{ required: true, message: 'please select your birthday', trigger }],
  occupationId: [
    { required: true, type: 'number', message: 'please select any Occupation', trigger },
  ],
  sex: [{ required: true, message: 'please select your sex', trigger }],
}

// change file to base64 string
function toBase64(file: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader()
    reader.onload = () => resolve(reader.result as string)
    reader.onerror = reject
    reader.readAsDataURL(file)
  })
}

// on file change event
async function onFileChange(uploadFile: UploadFile) {
  const file = uploadFile.raw
  if (!file) {
    return
  }

  if (file.size > fileSizeLimit * 1024 * 1024) {
    ElMessage.error(`File size must not exceed ${fileSizeLimit} MB`)

    return
  }

  try {
    form.profile = await toBase64(file)
    formRef.value?.validateField('profile')
  } catch {
    ElMessage.error('Cannot read this file')
  }
}

// submit form
const saving = ref(false)

async function onSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    ElMessage.error('Form validation failed')
    return
  }
  saving.value = true
  try {
    const data = await saveUser({ ...form, occupationId: form.occupationId! })
    ElNotification.success({ title: `Saved successfully Id : ${data.id}` })
    formRef.value?.resetFields()
  } catch (err) {
    // 409: email already registered
    if (getStatus(err) === 409) {
      ElNotification.error({ title: `Email is already registered` })
      takenEmail.value = form.email
      formRef.value?.validateField('email')
    } else if (getStatus(err) === 400) {
      ElNotification.error({ title: `Invalid occupation` })
    } else {
      ElNotification.error({ title: `Failed to save user` })
    }
  } finally {
    saving.value = false
  }
}

// clear form
async function onClear() {
  ElMessage.info('Form cleared')
  formRef.value?.resetFields()
}
</script>

<template>
  <div class="flex flex-col w-full items-center gap-6">
    <div
      class="relative flex flex-col items-center w-6/12 mt-30 border-0! rounded-2xl raised bg-linear-to-b from-(--primary)/30 to-white"
    >
      <el-form
        ref="formRef"
        :model="form"
        :rules="rules"
        label-position="top"
        class="p-6 pt-24 flex flex-col items-center w-full"
      >
        <div class="grid grid-cols-2 gap-x-4 gap-y-2 w-full">
          <div class="absolute top-0 inset-x-0 -translate-y-1/2 flex justify-center">
            <el-form-item prop="profile" class="mb-0!">
              <div class="flex items-center gap-4">
                <el-upload
                  accept="image/jpeg,image/png,image/webp"
                  :auto-upload="false"
                  :show-file-list="false"
                  :on-change="onFileChange"
                >
                  <button
                    type="button"
                    class="grid size-40 cursor-pointer place-items-center overflow-hidden rounded-full border-5 border-white bg-gray-50 text-gray-400 transition hover:scale-95 raised"
                  >
                    <img
                      v-if="form.profile"
                      :src="form.profile"
                      alt="profile"
                      class="size-full object-cover"
                    />
                    <User v-else :size="60" />
                  </button>
                </el-upload>
              </div>
              <template #error="{ error }">
                <p
                  class="absolute top-full left-1/2 -translate-x-1/2 whitespace-nowrap text-xs text-red-500"
                >
                  {{ error }}
                </p>
              </template>
            </el-form-item>
          </div>
          <div class="col-span-2 text-center">
            <h4 class="text-xl font-semibold text-gray-600">Create your profile</h4>
          </div>
          <el-form-item label="FirstName" prop="firstName">
            <el-input v-model="form.firstName" />
          </el-form-item>

          <el-form-item label="LastName" prop="lastName">
            <el-input v-model="form.lastName" />
          </el-form-item>

          <el-form-item label="Email" prop="email">
            <el-input v-model="form.email" />
          </el-form-item>

          <el-form-item label="Phone" prop="phone">
            <el-input
              v-model="form.phone"
              maxlength="10"
              inputmode="numeric"
              @input="form.phone = form.phone.replace(/\D/g, '')"
            />
          </el-form-item>

          <el-form-item label="Birthday" prop="birthday">
            <el-date-picker v-model="form.birthday" class="w-full!" value-format="YYYY-MM-DD" />
          </el-form-item>

          <el-form-item label="Occupation" prop="occupationId" class="">
            <el-select
              v-model="form.occupationId"
              placeholder="please select your occupation"
              :loading="occupationsLoading"
            >
              <el-option v-for="o in occupations" :key="o.id" :label="o.nameEn" :value="o.id" />
            </el-select>
          </el-form-item>
          <div class="col-span-2 flex justify-center">
            <el-form-item prop="sex" class="error-center">
              <el-radio-group v-model="form.sex" class="flex gap-4">
                <el-radio
                  v-for="s in SEX_OPTIONS"
                  :key="s.value"
                  :value="s.value"
                  :style="{ '--option-color': s.color }"
                  class="raised option-pill px-2 rounded-2xl"
                >
                  <span class="flex items-center">
                    <component :is="s.icon" :size="16" />
                    <span
                      class="overflow-hidden whitespace-nowrap transition-all duration-300"
                      :class="
                        s.value === form.sex ? 'max-w-24 ml-1.5 opacity-100' : 'max-w-0 opacity-0'
                      "
                    >
                      {{ s.label }}
                    </span>
                  </span>
                </el-radio>
              </el-radio-group>
              <template #error="{ error }">
                <p
                  class="absolute top-full left-1/2 -translate-x-1/2 whitespace-nowrap text-xs text-red-500"
                >
                  {{ error }}
                </p>
              </template>
            </el-form-item>
          </div>
          <div class="flex justify-center gap-4 col-span-2 border-t border-gray-200 pt-4">
            <el-button type="primary" :loading="saving" @click="onSubmit" class="raised w-36"
              >Save</el-button
            >
            <el-button type="secondary" @click="onClear" class="raised">Clear</el-button>
          </div>
        </div>
      </el-form>
    </div>
  </div>
</template>
