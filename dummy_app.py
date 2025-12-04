 # -*- coding: utf-8 -*-
"""
Created on Wed Dec  3 14:58:46 2025

@author: Nicholas.Harding
"""

# a dummy application to show how an ESAPI plug in could launch a python exe
# this would need converting into an exe using pyinstaller or similar
import sys

# uncomment for live
details = sys.argv[1].split(';')
eclipse_patient_id = details[0]
eclipse_course_id = details[1]
eclipse_plan_id = details[2]

# comment out for live
#eclipse_patient_id = "IDxxxxxxx"
#eclipse_course_id = "1 Breast"
#eclipse_plan_id = "Left Breast"

print('Loading python application...')
print("Received these details from Eclipse:")
print(f"   Patient ID: {eclipse_patient_id}")
print(f"   Course ID: {eclipse_course_id}")
print(f"   Plan ID: {eclipse_plan_id}")
print("I could now do some stuff like interrogate some other software via an API etc.")
input("Return key to exit.")
sys.exit()