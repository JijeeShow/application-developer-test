<script setup lang="ts">
import { reactive, ref } from 'vue'
import type { FormInstance, FormRules, UploadFile } from 'element-plus'
import { ElMessage, ElNotification } from 'element-plus'

const formRef = ref<FormInstance>()
const form = reactive({
  firstName: '',
  lastName: '',
  email: '',
  phone: '',
  profile: '',
  birthday: '',
  occupation: '',
  sex: '',
})

// trigger 'change' = validate every time the value changes (while typing)
const trigger = ['blur', 'change']

const rules: FormRules = {
  firstName: [{ required: true, message: 'please provide your first name', trigger }],
  lastName: [{ required: true, message: 'please provide your last name', trigger }],
  email: [
    { required: true, message: 'please provide your Email', trigger },
    { type: 'email', message: 'please provide a valid Email', trigger },
  ],
  phone: [
    { required: true, message: 'please provide your Phone number', trigger },
    { pattern: /^0\d{8,9}$/, message: 'please enter a valid Phone number', trigger },
  ],
  profile: [{ required: true, message: 'please upload a profile image', trigger }],
  birthday: [{ required: true, message: 'please select your birthday', trigger }],
  occupation: [{ required: true, message: 'please select your occupation', trigger }],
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

  if (file.size > 0.01 * 1024 * 1024) {
    ElMessage.error(`File size must not exceed 5 MB`)

    return
  }

  form.profile = await toBase64(file)
  formRef.value?.validateField('profile')
}

// remove profile image
function removeProfile() {
  form.profile = ''
}

// submit form
async function onSubmit() {
  const validate = await formRef.value?.validate()
}

// clear form
async function onClear() {
  ElNotification.info({
    title: 'File size exceeded',
    message: 'Please select a file smaller than 5 MB.',
    duration: 5000,
  })
  formRef.value?.resetFields()
}
</script>

<template>
  <div>
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-position="top"
      class="p-6 flex flex-col items-center"
    >
      <div class="grid grid-cols-2 gap-4 w-full">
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
          <el-input v-model="form.phone" />
        </el-form-item>

        <el-form-item label="Profile" prop="profile">
          <div class="flex items-center gap-4">
            <el-upload
              accept="image/jpeg,image/png,image/webp"
              :auto-upload="false"
              :show-file-list="false"
              :on-change="onFileChange"
            >
              <el-button>{{ form.profile ? 'Change Image' : 'Select Image' }}</el-button>
            </el-upload>
            <img
              v-if="form.profile"
              :src="form.profile"
              alt="profile"
              class="w-20 h-20 rounded-md object-cover border border-gray-300"
            />
            <el-button v-if="form.profile" link type="danger" @click="removeProfile"
              >Delete Image</el-button
            >
          </div>
        </el-form-item>

        <el-form-item label="Birthday" prop="birthday">
          <el-date-picker v-model="form.birthday" class="w-full!" />
        </el-form-item>

        <el-form-item label="Occupation" prop="occupation" class="col-span-2 w-6/12">
          <el-select v-model="form.occupation" placeholder="please select your occupation">
            <el-option label="Programmer" value="programmer" />
            <el-option label="Designer" value="designer" />
            <el-option label="Writer" value="writer" />
          </el-select>
        </el-form-item>
        <el-form-item label="Sex" prop="sex" class="col-span-2">
          <el-radio-group v-model="form.sex">
            <el-radio label="M">Male</el-radio>
            <el-radio label="F">Female</el-radio>
          </el-radio-group>
        </el-form-item>
      </div>
      <div>
        <el-button
          type="primary"
          @click="onSubmit"
          class="bg-green-600! hover:bg-green-700! border-0!"
          >Save</el-button
        >
        <el-button type="secondary" @click="onClear">Clear</el-button>
      </div>
    </el-form>
  </div>
</template>
