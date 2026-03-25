export interface DoctorListResult {
  items: DoctorListItem[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface DoctorListItem {
  id: string;
  displayName: string;
  syntheticProfileCode: string;
  active: boolean;
  specialty: string;
  subspecialties: string[];
  acceptedInsurances: string[];
  telehealthSupported: boolean;
  languages: string[];
  visitTypes: string[];
  experienceLevel: string;
  yearsExperience: number;
  dailyCapacity: number;
  isSynthetic: boolean;
}

export interface DoctorDetail extends DoctorListItem {
  scheduleTemplates: DoctorScheduleTemplate[];
  referralPatterns: ReferralPattern[];
  createdUtc: string;
  updatedUtc: string;
}

export interface DoctorScheduleTemplate {
  dayOfWeek: string;
  startTime: string;
  endTime: string;
  slotLengthMinutes: number;
  note?: string | null;
}

export interface ReferralPattern {
  specialty: string;
  rationale: string;
  priority: number;
}

export interface DoctorGenerationRequest {
  seed: number;
  count: number;
}

export interface DoctorGenerationResult {
  doctors: DoctorDetail[];
  seed: number;
  requestedCount: number;
}
